using Duckov.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DuckovSxerXianHeDaoJian
{
    public class SlashAttack:MonoBehaviour
    {
        bool isRun = false;
        public Collider useCollider;
        private Collider[] colliders;
        public float speed = 1f;
        public float time = 5f;

        float usedamage = 1;

        ItemAgent_MeleeWeapon weapon;
        Vector3 moveDir = Vector3.zero;
        public void Run(Vector3 dir,float damage, ItemAgent_MeleeWeapon weapon0)
        {
            moveDir = dir;
            usedamage = damage;
            weapon = weapon0;
            isRun = true;
        }

        void Update()
        {
            if (isRun)
            {
                if (time >= 0)
                {
                    time -= Time.deltaTime;
                    
                    //检测伤害




                    //移动
                    Vector3 movement = moveDir.normalized * speed * Time.deltaTime;
                    transform.Translate(movement, Space.World); // 按世界坐标系移动
                }
                else
                {
                    Destroy(gameObject);
                    isRun = false;
                }
            }

        }


        void OnTriggerEnter(Collider other)
        {
            
            //int objLayer = other.gameObject.layer;
            //bool isInLayerMask = (GameplayDataSettings.Layers.damageReceiverLayerMask.value & (1 << objLayer)) != 0;
            //if (isInLayerMask)
            {
                
                DamageReceiver component = other.transform.GetComponentInChildren<DamageReceiver>();
                
                
                if (!(component == null) && Team.IsEnemy(CharacterMainControl.Main.Team,component.Team))
                {
                    
                    //Health health = component.health;

                    DamageInfo damageInfo = new DamageInfo(CharacterMainControl.Main);
                    damageInfo.damageValue = weapon.Damage * CharacterMainControl.Main.MeleeDamageMultiplier;
                    damageInfo.armorPiercing = weapon.ArmorPiercing;
                    damageInfo.critDamageFactor = weapon.CritDamageFactor * (1f + weapon.CharacterCritDamageGain);
                    damageInfo.critRate = weapon.CritRate * (1f + weapon.CharacterCritRateGain);
                    damageInfo.crit = -1;
                    damageInfo.damageNormal = -transform.right;
                    damageInfo.damagePoint = other.transform.position;
                    damageInfo.damagePoint.y = base.transform.position.y;
                    damageInfo.fromWeaponItemID = weapon.Item.TypeID;
                    damageInfo.bleedChance = weapon.BleedChance;
                    //if (weapon.setting!=null)
                    //{
                    //    damageInfo.isExplosion = this.setting.dealExplosionDamage;
                    //    damageInfo.elementFactors.Add(new ElementFactor(this.setting.element, 1f));
                    //    damageInfo.buff = this.setting.buff;
                    //    damageInfo.buffChance = this.setting.buffChance;
                    //}
                    component.Hurt(damageInfo);
                    component.AddBuff(GameplayDataSettings.Buffs.Pain, CharacterMainControl.Main);



                    //if (health)
                    //{
                    //    CharacterMainControl characterMainControl = health.TryGetCharacter();
                    //    if (characterMainControl == base.Holder || (characterMainControl && characterMainControl.Dashing))
                    //    {
                    //        goto IL_30A;
                    //    }
                    //}
                }
               
               
            }
           
        }



  


    }
}

