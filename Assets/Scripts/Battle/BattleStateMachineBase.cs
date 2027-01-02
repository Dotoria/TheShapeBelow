using System.Collections.Generic;
using Character;
using UnityEngine;

namespace Battle
{
    public abstract class BattleStateMachineBase
    {
        public enum EBattleUnitState
        {
            None,
            Idle,
            Attack,
        }
        
        protected readonly IBattleUnit _unit;
        protected readonly Movement _movement;
        protected IReadOnlyList<IBattleUnit> _target;
        protected float _lastAttackTime;
        private EBattleUnitState _currentState;

        protected BattleStateMachineBase(IBattleUnit unit, Movement movement)
        {
            _unit = unit;
            _movement = movement;
        }

        public void ChangeState(EBattleUnitState nextState)
        {
            _currentState = nextState;
        }

        public void Update()
        {
            if (_unit.IsDead)
            {
                Dead();
                return;
            }

            switch (_currentState)
            {
                case EBattleUnitState.Idle:
                    Idle();
                    break;

                case EBattleUnitState.Attack:
                    Attack();
                    break;
            }

            Move();
        }

        protected abstract void Idle();
        protected abstract void Move();
        protected abstract void Attack();
        protected abstract void Dead();
    }
}