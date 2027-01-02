using UnityEngine;

namespace Character
{
    public class AllyController
    {
        private const int MAX_MEMBERS = 6;
        private const float DEFAULT_DISTANCE = 1.5f;
        
        private CharacterBase[] _members = new CharacterBase[MAX_MEMBERS];
        private Vector3[] _targetPositions = new Vector3[MAX_MEMBERS];
        
        private int _totalMembers = 0;

        public void UpdatePosition()
        {
            if (_totalMembers == 0)
                return;
            
            int targetAngle = 180 - 360 / _totalMembers;
            for (int i = 1; i < _totalMembers; i++)
            {
                if (_members[i] == null)
                    return;

                if (_totalMembers < 3)
                {
                    _targetPositions[i] = _members[0].Position + Vector3.down * DEFAULT_DISTANCE;
                    return;
                }

                Vector3 leftDir = _members[i - 1].Position - _members[i].Position;
                Vector3 rightDir = _members[(i + 1) % _totalMembers].Position - _members[i].Position;
                
                float angle = Vector3.Angle(leftDir, rightDir);

                if (angle > targetAngle)
                {
                    _targetPositions[i] = leftDir.sqrMagnitude > rightDir.sqrMagnitude
                        ? _members[i - 1].Position + leftDir.normalized * DEFAULT_DISTANCE
                        : _members[(i + 1) % _totalMembers].Position + rightDir.normalized * DEFAULT_DISTANCE;
                }
                else
                {
                    _targetPositions[i] = leftDir.sqrMagnitude < rightDir.sqrMagnitude
                        ? _members[i - 1].Position - leftDir.normalized * DEFAULT_DISTANCE
                        : _members[(i + 1) % _totalMembers].Position - rightDir.normalized * DEFAULT_DISTANCE;
                }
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

            Vector3 leftPos = _members[idx - 1].Position;
            Vector3 rightPos = _members[(idx + 1) % _totalMembers].Position;
            return - (rightPos + leftPos) / 2;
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