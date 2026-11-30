using Content.Shared._SpL.Components;
using Content.Shared._Starlight.Combat.Ranged.Pierce;
using Content.Shared._Starlight.Weapon;
using Content.Shared.Actions;
using Content.Shared.Armor;
using Content.Shared.Cuffs.Components;
using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.DoAfter;
using Content.Shared.Inventory;
using Content.Shared.Starlight.Antags.Abductor;
using Content.Shared.Starlight.Medical.Surgery;
using Content.Shared.Weapons.Hitscan.Components;
using Content.Shared.Weapons.Hitscan.Events;
using Content.Shared.Weapons.Melee.Events;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Server._Starlight.Combat.Ranged;

public sealed partial class PierceSystem : EntitySystem
{
    [Dependency] private readonly IRobustRandom _rand = default!;
    [Dependency] private readonly ILogManager _logManager = default!;
    private ISawmill _sawmill = default!;
    private EntityQuery<HitscanReflectComponent> _reflectQuery;

    public override void Initialize()
    {
        _reflectQuery = GetEntityQuery<HitscanReflectComponent>();

        SubscribeLocalEvent<HitscanPierceComponent, HitscanRaycastFiredEvent>(OnHitscanHit);
        SubscribeLocalEvent<PierceableComponent, HitScanPierceAttemptEvent>(OnPierceablePierce);
        SubscribeLocalEvent<PierceableComponent, InventoryRelayedEvent<HitScanPierceAttemptEvent>>(OnArmorPierce);
        base.Initialize();
    }

    private void OnHitscanHit(Entity<HitscanPierceComponent> hitscan, ref HitscanRaycastFiredEvent args)
    {
        _sawmill = _logManager.GetSawmill("u");
        var data = args.Data;

        if (data.HitEntity == null)
            return;
        bool wallhax = TryComp(data.Gun, out WallHaxComponent? comp);
        int maxRef = 10;
        var random = 0f;
        // SpL: Always pierce with wallbang component.
        if (!wallhax)
        {
            if (hitscan.Comp.Chance <= 0)
                return;
            if (hitscan.Comp.Chance < 1 && !_rand.Prob(hitscan.Comp.Chance))
                return;

            // If we're at our maximum recursion depth, don't try to pierce
            if (!_reflectQuery.TryComp(hitscan.Owner, out var reflect) || reflect.CurrentReflections > reflect.MaxReflections)
                return;

            var ev = new HitScanPierceAttemptEvent(hitscan.Comp.PierceLevel, true);
            RaiseLocalEvent(data.HitEntity.Value, ref ev);

            if (!ev.Pierced)
                return;

            reflect.CurrentReflections++;

            // Give it a little bit of swim
            random = _rand.NextFloat(-hitscan.Comp.Deviation, hitscan.Comp.Deviation);
        }
        else
        {
            if (!_reflectQuery.TryComp(hitscan.Owner, out var reflect) || reflect.CurrentReflections > reflect.MaxReflections)
                return;
            var ev = new HitScanPierceAttemptEvent(hitscan.Comp.PierceLevel, true);
            reflect.CurrentReflections++;
            RaiseLocalEvent(data.HitEntity.Value, ref ev);
        }

        var fromEffect = Transform(data.HitEntity.Value).Coordinates;
        if (Transform(data.HitEntity.Value).MapUid is { } hitMap && data.HitPosition is { } hitPosition)
            fromEffect = new EntityCoordinates(hitMap, hitPosition);

        var dir = (data.ShotDirection.ToAngle() + random).ToVec(); // Starlight-edit

        var hitFiredEvent = new HitscanTraceEvent
        {
            FromCoordinates = fromEffect,
            ToCoordinates = fromEffect.Offset(dir), // Starlight-edit
            ShotDirection = dir, // Starlight-edit
            Gun = data.Gun,
            Shooter = data.HitEntity.Value,
            OutputTrace = data.OutputTrace,
        };

        RaiseLocalEvent(hitscan, ref hitFiredEvent);
    }

    private void OnArmorPierce(Entity<PierceableComponent> ent, ref InventoryRelayedEvent<HitScanPierceAttemptEvent> args)
    {
        if ((byte)ent.Comp.Level > (byte)args.Args.Level)
            args.Args.Pierced = false;
    }

    private void OnPierceablePierce(Entity<PierceableComponent> ent, ref HitScanPierceAttemptEvent args)
    {
        if ((byte)ent.Comp.Level > (byte)args.Level)
            args.Pierced = false;
    }
}
