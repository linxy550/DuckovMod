using Duckov.Scenes;
using HarmonyLib;
using ItemStatsSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

namespace DuckovSxerXianHeDaoJian
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {

        public GameObject saveSlashObj;

        float flySpeed = 11f;
        float useTime = 5f;
        float damageValue = 10f;


        public bool isOpen = false;

        private Harmony harmony;
        void OnEnable()
        {
            LevelManager.OnAfterLevelInitialized += AddLevelInitializedAction;

            this.harmony = new Harmony("Sxer.DuckovSxerXianHeDaoJian");
            this.harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
        void OnDisable()
        {
            LevelManager.OnAfterLevelInitialized -= AddLevelInitializedAction;
            this.harmony.UnpatchAll("Sxer.DuckovSxerXianHeDaoJian");
        }

        // 长按所需时间（秒）
        public float requiredHoldTime = 1f;
        // 记录当前按住的时间
        private float currentHoldTime = 0f;
        // 是否正在按住按键
        private bool isHolding = false;
        void Update()
        {
            // 检测L键是否被按下
            if (Input.GetKeyDown(KeyCode.X))
            {
                isHolding = true;
                currentHoldTime = 0f; // 重置计时
            }

            // 当按键被按住时计时
            if (isHolding && Input.GetKey(KeyCode.X))
            {
                currentHoldTime += Time.deltaTime;

                // 当按住时间达到要求时触发事件
                if (currentHoldTime >= requiredHoldTime)
                {
                    OnLongPressTriggered();
                    isHolding = false; // 防止重复触发
                }
            }
            // 当按键松开时重置状态
            if (Input.GetKeyUp(KeyCode.X))
            {
                isHolding = false;
            }

        }

        


        void OnLongPressTriggered()
        {
            isOpen = !isOpen;
        }

        void AddLevelInitializedAction()
        {
            CharacterMainControl characterMain = LevelManager.Instance.MainCharacter;
            CA_Attack attackAction = characterMain.attackAction;
            attackAction.OnAttack -= MoreAttackEffect;
            attackAction.OnAttack += MoreAttackEffect;

            GetOrCreateSlash();
        }

        //生成光剑对象
        void MoreAttackEffect()
        {
            try
            {
                if (!isOpen)
                    return;

                GameObject newTempSlash = GetOrCreateSlash();

                if (newTempSlash == null)
                    return;

                CharacterMainControl characterController = LevelManager.Instance.MainCharacter;
                ItemAgent_MeleeWeapon meleeWeapon = characterController.GetMeleeWeapon();
                if (characterController == null || meleeWeapon == null)
                    return;

                //获取当前武器伤害
                float damageV = meleeWeapon.Damage;

                //生成剑气
                Vector3 position = characterController.transform.position;
                position.y = meleeWeapon.transform.position.y;
                GameObject tempObj = Instantiate(newTempSlash, position, Quaternion.LookRotation(characterController.modelRoot.forward, Vector3.up));
                MultiSceneCore.MoveToActiveWithScene(tempObj, SceneManager.GetActiveScene().buildIndex);
                SlashAttack attack = tempObj.GetComponent<SlashAttack>();
                attack.Run(characterController.modelRoot.forward, 100, meleeWeapon);

                //tempObj.transform.SetParent(base.transform);

            }
            catch { }
        }

        GameObject GetOrCreateSlash()
        {
            if (saveSlashObj == null)
            {
                try
                {
                    ItemAgent_MeleeWeapon meleeWeapon = LevelManager.Instance.MainCharacter.GetMeleeWeapon();
                    GameObject slash = meleeWeapon.slashFx;
                    slash.GetComponent<DestroyOvertime>().enabled = false;

                    saveSlashObj = GameObject.Instantiate(slash);

                    slash.GetComponent<DestroyOvertime>().enabled = true;


                    //效果生成：
                    Destroy(saveSlashObj.GetComponent<DestroyOvertime>());
                    ParticleSystem particle = saveSlashObj.GetComponent<ParticleSystem>();
                    
                    ParticleSystem.MainModule main = particle.main;
                    main.startLifetime = 1f;
                    main.loop = true;
                    BoxCollider box = saveSlashObj.AddComponent<BoxCollider>();
                    box.center = new Vector3(0,0,0.5f);
                    box.size = new Vector3(1f, 2f, 0.4f);
                    box.isTrigger = true;

                    //添加脚本
                    SlashAttack att = saveSlashObj.AddComponent<SlashAttack>();
                    att.time = this.useTime;
                    att.speed = this.flySpeed;
                    att.useCollider = box;

                }
                catch {
                    saveSlashObj = null;
                    return null;
                }
            }

            return saveSlashObj;

        }


        


    }
}
