using Character;
using UnityEngine;

namespace Battle
{
    public class FriendStateMachine : BattleStateMachineBase
    {
        public FriendStateMachine(IBattleUnit unit, Movement movement) : base(unit, movement)
        {
            BattleController.Ally.AddMember(_unit as CharacterBase);
        }

        protected override void Idle()
        {
            _target = _unit.FindTarget();

            if (_target == null || _target.Count == 0 || _target[0].IsDead)
                return;
            
            ChangeState(EBattleUnitState.Attack);
        }

        protected override void Move()
        {
            Vector3 targetPosition = BattleController.Ally.GetPosition(_unit as CharacterBase);
            _movement.Move(targetPosition - _unit.Position);
            
            if (_target == null || _target.Count == 0 || _target[0].IsDead)
                _movement.Rotate(BattleController.Ally.GetDirection(_unit as CharacterBase));
            else
                _movement.Rotate(_target[0].Position);
        }

        protected override void Attack()
        {
            if (_target == null || _target.Count == 0 || _target[0].IsDead)
            {
                ChangeState(EBattleUnitState.Idle);
                return;
            }

            IBattleUnit target = _target[0];

            float sqrDistance = (target.Position - _unit.Position).sqrMagnitude;
            if (sqrDistance > _unit.AttackRange * _unit.AttackRange)
            {
                ChangeState(EBattleUnitState.Idle);
                return;
            }

            if (Time.time < _lastAttackTime + _unit.AttackCooldown)
                return;

            _lastAttackTime = Time.time;

            _unit.Attack();
            target.TakeDamage(_unit.AttackPower);
        }

        protected override void Dead()
        {
            BattleController.Ally.RemoveMember(_unit as CharacterBase);
        }
    }
}