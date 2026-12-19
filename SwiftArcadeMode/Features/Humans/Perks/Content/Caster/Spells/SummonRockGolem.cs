namespace SwiftArcadeMode.Features.Humans.Perks.Content.Caster.Spells
{
    using Footprinting;
    using LabApi.Features.Wrappers;
    using PlayerRoles;
    using PlayerStatsSystem;
    using SwiftArcadeMode.Utils.Deployable;
    using SwiftArcadeMode.Utils.Extensions;
    using SwiftArcadeMode.Utils.Visuals;
    using UnityEngine;

    public class SummonRockGolem : SummonSpell
    {
        public SummonRockGolem(CasterBase caster)
            : base(caster)
        {
        }

        public override string Name => "Summon Rock Golem";

        public override Color BaseColor => new(0.3f, 0.3f, 0.3f);

        public override int RankIndex => 1;

        public override float CastTime => 1f;

        public override DeployableBase Create(Vector3 loc)
        {
            Golem golem = new(this, Caster.Player.DisplayName + "'s Rock Golem", "RockGolem", loc, Quaternion.identity);
            golem.Initialize();
            return golem;
        }

        public class Golem(SpellBase spell, string name, string schematicName, Vector3 position, Quaternion rotation)
            : TurretSummon(spell, name, schematicName, position, rotation)
        {
            private Vector3 damp;
            private Vector3 vel;
            private Player? prevTarget;

            public override string TypeName => "Rock Golem";

            public override float Range => 10;

            public override float Delay => 2.5f;

            public override float MaxHealth => 200f;

            public override float DestroyRange => 20f;

            public override void Attack(Player target)
            {
                prevTarget = target;

                if (!VectorExtensions.SolveBallisticArc(Head.Transform.position, Head.Transform.position.PredictPosition(target.Position, damp, 12f), 12f, false, out Vector3 velocity))
                    return;

                Vector3 direction = velocity.normalized;
                new Projectile(Spell, Owner, Head.Transform.position, Quaternion.LookRotation(direction), direction * 12f, 5f).Init();
            }

            public override void Tick()
            {
                base.Tick();

                if (prevTarget == null)
                    return;

                damp = Vector3.SmoothDamp(damp, prevTarget.Velocity, ref vel, 0.2f);
            }

            public class Projectile(SpellBase spell, Player owner, Vector3 initialPosition, Quaternion initialRotation, Vector3 initialVelocity, float lifetime = 10)
                : CasterBase.MagicProjectileBase(spell, owner, initialPosition, initialRotation, initialVelocity, lifetime)
            {
                public override bool UseGravity => true;

                public override float CollisionRadius => 0.2f;

                public override string SchematicName => "RockProjectile";

                public override void Hit(Collision col, ReferenceHub? hit)
                {
                    if (hit)
                    {
                        float damage = 50f;

                        hit.playerStats.DealDamage(new ExplosionDamageHandler(new Footprint(Owner.ReferenceHub), new Footprint(hit), InitialVelocity, damage * (hit.IsSCP() ? 2.5f : 1f), 30, ExplosionType.Grenade));
                        Owner.SendHitMarker(2f);
                    }

                    if (Rigidbody)
                    {
                        SchematicEffect.Create("RockHit", Rigidbody.position, Rigidbody.rotation, Vector3.one, 0.4f);
                        Spell.PlaySound(Rigidbody.position, "hit");
                    }

                    Destroy();
                }
            }
        }
    }
}
