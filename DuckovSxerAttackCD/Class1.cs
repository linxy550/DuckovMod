using ItemStatsSystem;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace DuckovSxerAttackCD
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        void OnEnable()
        {
            LevelManager.OnAfterLevelInitialized += Testtt;
        }


        SxerActionProgressHUD myProgressHUD;
        void Testtt()
        {
            LevelManager.Instance.MainCharacter.OnAttackEvent -= AttackEventCallBack;
            LevelManager.Instance.MainCharacter.OnAttackEvent += AttackEventCallBack;

            LevelManager.Instance.MainCharacter.OnActionStartEvent -= AAA;
            LevelManager.Instance.MainCharacter.OnActionStartEvent += AAA;


            //场景生成进度条组件
            HUDManager hudManager = LevelManager.Instance.transform.GetComponentInChildren<HUDManager>();
            if (hudManager != null)
            {
                //ActionProgressHUD aphud = hudManager.transform.GetComponentInChildren<ActionProgressHUD>();
                ActionProgressHUD aphud = hudManager.transform.Find("ActionProgress_Slider").GetComponent<ActionProgressHUD>();
                if (aphud != null)
                {
                    //复制对象
                    GameObject myProgressHud = GameObject.Instantiate(aphud.gameObject, hudManager.transform);
                    myProgressHud.name = "SxerProgressHUD";
                    //加上自己的脚本
                    SxerActionProgressHUD sxerPHUD = myProgressHud.AddComponent<SxerActionProgressHUD>();
                    ActionProgressHUD oldHUD = myProgressHud.GetComponent<ActionProgressHUD>();
                    //获取对象
                    sxerPHUD.fillImage = oldHUD.fillImage;
                    sxerPHUD.parentCanvasGroup = oldHUD.parentCanvasGroup;
                    sxerPHUD.stopIndicator = oldHUD.stopIndicator;
                    sxerPHUD.stopIndicator.SetActive(false);//不要文字，只显示进度条
                                                            //剔除原脚本
                    Destroy(oldHUD);

                    myProgressHUD = sxerPHUD;
                }
                
            }
        }

        void AAA(CharacterActionBase actionBase)
        {
            try
            {
                CA_Dash dash = (CA_Dash)actionBase;
                if (dash != null)
                {
                    float allTime = dash.dashTime + dash.coolTime;
                    if (myProgressHUD != null)
                        myProgressHUD.ShowProgress(allTime);
                }
            }
            catch { }
           
        }


        void AttackEventCallBack(DuckovItemAgent itemAgent)
        {
            try
            {
                ItemAgent_MeleeWeapon weapon = (ItemAgent_MeleeWeapon)itemAgent;
                if (weapon != null)
                {
                    float cd = 1f / weapon.AttackSpeed;

                    //进度条
                    if (myProgressHUD != null)
                        myProgressHUD.ShowProgress(cd);

                }
            }
            catch { }
        

        }


        void OnDisable()
        {
            LevelManager.OnAfterLevelInitialized -= Testtt;

            LevelManager.Instance.MainCharacter.OnAttackEvent -= AttackEventCallBack;
            LevelManager.Instance.MainCharacter.OnActionStartEvent -= AAA;
        }

    }
}
