using Battle;
using UnityEngine;
using Util;

namespace Character
{
    public class Friend : CharacterBase, IBattleUnit, IPoolable
    {
        public enum EFriendType
        {
            Default,
            Healer,
            Dealer,
            Tanker
        }

        public EFriendType FriendType { get; private set; }
        public float MaxHp { get; private set; }
        public float CurrentHp { get; private set; }
        public float MoveSpeed { get; private set; }
        public float AttackPower { get; private set; }
        public float AttackRange { get; private set; }
        public float AttackCooldown { get; private set; }
        public bool IsDead => CurrentHp <= 0f;
        
        private BattleStateMachineBase _stateMachine;

        public void ApplyConfig(CharacterData<Friend, EFriendType> config)
        {
            FriendType = config.characterType;
            MaxHp = config.maxHp;
            MoveSpeed = config.moveSpeed;
            AttackPower = config.attackPower;
            AttackRange = config.attackRange;
            AttackCooldown = config.attackCooldown;
            SetColor(config.color);
        }

        protected override void SetDefaultValues()
        {
        }

        public void OnSpawned()
        {
            CurrentHp = MaxHp;
            _movement.SetMoveSpeed(MoveSpeed);
            _movement.Stop();
            gameObject.SetActive(true);
            
            if (_stateMachine == null)
                _stateMachine = new FriendStateMachine(this, _movement);
            _stateMachine.ChangeState(BattleStateMachineBase.EBattleUnitState.Idle);
            BattleController.Ally.AddMember(this);
        }

        public void OnDespawned()
        {
            BattleController.Ally.RemoveMember(this);
            _movement?.Stop();
            gameObject.SetActive(false);
        }
        
        public void Attack()
        {
        }
        
        public void TakeDamage(float damage)
        {
            damage = CurrentHp < damage ? CurrentHp : damage;
            CurrentHp -= damage;
        }
        
        private void Update()
        {
            if (_stateMachine == null)
                return;
            
            _stateMachine.Update();
        }
    }
}