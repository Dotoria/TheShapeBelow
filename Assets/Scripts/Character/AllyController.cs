using UnityEngine;
using Util;

namespace Character
{
    public class AllyController
    {
        private const int MAX_MEMBERS = 6;
        private const float DEFAULT_DISTANCE = 2.5f;
        private const float MOVEMENT_THRESHOLD = 0.001f;
        
        private CharacterBase[] _members = new CharacterBase[MAX_MEMBERS];
        private Vector3[] _targetPositions = new Vector3[MAX_MEMBERS];
        private Vector3 _center;
        private Vector3 _lastDirection = Vector3.up;
        
        private int _totalMembers = 0;

        public void UpdatePosition()
        {
            if (_totalMembers == 0 || _members[0] == null)
                return;

            if (InputController.Delta.sqrMagnitude >= MOVEMENT_THRESHOLD)
                _lastDirection = InputController.Delta.normalized;
            
            Vector3 anchor = _members[0].Position;
            _targetPositions[0] = anchor;
            if (_totalMembers == 1)
            {
                _center = anchor;
                return;
            }

            float radius = DEFAULT_DISTANCE / (2f * Mathf.Sin(Mathf.PI / _totalMembers));
            Vector3 radial = _lastDirection * radius;
            _center = anchor - radial;

            for (int i = 1; i < _totalMembers; i++)
            {
                float angle = 360f * i / _totalMembers;
                _targetPositions[i] = _center + Quaternion.Euler(0f, 0f, angle) * radial;
            }
        }

        public Vector3 GetPosition(CharacterBase member)
        {
            CharacterBase character = FindMember(member, out int idx);
            if (character == null)
                return Vector3.zero;
            
            return _targetPositions[idx];
        }

        public Vector3 GetDirection(CharacterBase member)
        {
            CharacterBase character = FindMember(member, out int idx);
            if (character == null || idx == 0)
                return Vector3.zero;

            Vector3 position = character.Position;
            Vector3 outward = position - _center;
            if (outward.sqrMagnitude < MOVEMENT_THRESHOLD)
                outward = _targetPositions[idx] - _center;

            return position + outward;
        }

        public void AddMember(CharacterBase member)
        {
            if (member == null || _totalMembers >= MAX_MEMBERS)
                return;

            if (FindMember(member, out _) != null)
                return;
            
            _members[_totalMembers] = member;
            _totalMembers++;
        }

        public void RemoveMember(CharacterBase member)
        {
            CharacterBase character = FindMember(member, out int idx);
            
            if (character == null)
                return;
            
            for (int i = idx; i < _totalMembers - 1; i++)
            {
                _members[i] = _members[i + 1];
            }
            
            _totalMembers--;
            _members[_totalMembers] = null;
        }

        private CharacterBase FindMember(CharacterBase member, out int idx)
        {
            idx = -1;
            
            if (member == null)
                return null;
            
            for (int i = 0; i < _totalMembers; i++)
            {
                if (_members[i] == member)
                {
                    idx = i;
                    return _members[i];
                }
            }
            
            return null;
        }
    }
}