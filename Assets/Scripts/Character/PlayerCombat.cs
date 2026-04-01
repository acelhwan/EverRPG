using UnityEngine;
using AcelRPG.Data;

namespace AcelRPG.Character
{
    public class PlayerCombat : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _autoTargetRange = 5f;
        [SerializeField] private LayerMask _monsterLayer;

        private CharacterStats _stats;
        private SkillSlotManager _skillSlots;
        private Animator _animator;

        public System.Action<DamageReceiver, int> OnDealDamage;
        public System.Action<SkillData, int> OnSkillUsed;

        public void Initialize(CharacterStats stats, SkillSlotManager skillSlots)
        {
            _stats = stats;
            _skillSlots = skillSlots;
            _animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            _skillSlots?.UpdateCooldowns(Time.deltaTime);
        }

        public void BasicAttack()
        {
            if (_stats.IsDead) return;
            _animator?.SetTrigger("Attack");
            var target = FindClosestMonster(_autoTargetRange);
            if (target != null)
            {
                int damage = _stats.Atk;
                target.ReceiveDamage(damage);
                OnDealDamage?.Invoke(target, damage);
                FaceTarget(target.transform);
            }
        }

        public void UseSkill(int slotIndex)
        {
            if (_stats.IsDead) return;
            var skill = _skillSlots.GetSkill(slotIndex);
            if (skill == null) return;
            if (_skillSlots.IsOnCooldown(slotIndex)) return;
            if (!_stats.UseMp(skill.mpCost)) return;

            _skillSlots.StartCooldown(slotIndex);
            _animator?.SetTrigger(skill.animationTrigger);

            if (skill.targetType == SkillTargetType.SingleTarget)
            {
                var target = FindClosestMonster(skill.range);
                if (target != null)
                {
                    int damage = Mathf.RoundToInt(_stats.Atk * skill.damageMultiplier);
                    target.ReceiveDamage(damage);
                    FaceTarget(target.transform);
                }
            }
            else
            {
                var targets = FindMonstersInArea(skill.areaRadius);
                int damage = Mathf.RoundToInt(_stats.Atk * skill.damageMultiplier);
                foreach (var target in targets)
                    target.ReceiveDamage(damage);
            }

            OnSkillUsed?.Invoke(skill, slotIndex);
        }

        private DamageReceiver FindClosestMonster(float range)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, range, _monsterLayer);
            if (hits.Length == 0) return null;

            DamageReceiver closest = null;
            float closestDist = float.MaxValue;

            foreach (var hit in hits)
            {
                var receiver = hit.GetComponent<DamageReceiver>();
                if (receiver == null || receiver.Stats.IsDead) continue;
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = receiver;
                }
            }
            return closest;
        }

        private DamageReceiver[] FindMonstersInArea(float radius)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, radius, _monsterLayer);
            var results = new System.Collections.Generic.List<DamageReceiver>();
            foreach (var hit in hits)
            {
                var receiver = hit.GetComponent<DamageReceiver>();
                if (receiver != null && !receiver.Stats.IsDead)
                    results.Add(receiver);
            }
            return results.ToArray();
        }

        private void FaceTarget(Transform target)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            dir.y = 0;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
