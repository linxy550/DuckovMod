using Duckov.Scenes;
using System;
using UnityEngine;

namespace DuckovSxerQuanLai
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q) && Input.GetKeyDown(KeyCode.L))
            {
                MultiSceneCore obj = GameObject.FindObjectOfType<MultiSceneCore>();
                if (obj)
                {
                    CountDownArea[] allchild = obj.GetComponentsInChildren<CountDownArea>();
                    if (allchild.Length > 0)
                    {
                        GameObject useTel = null;

                        //随机找个倒霉蛋用
                        for (int i = 0; i < allchild.Length; i++)
                        {
                            if (allchild[i].name.Contains("Exit"))
                            {
                                useTel = allchild[i].gameObject;
                                break;
                            }
                        }
                        //移到角色位置
                        if (useTel != null)
                        {
                            useTel.transform.position = LevelManager.Instance.MainCharacter.transform.position + new Vector3(0, 0.1f, 0);
                        }
                    }
                }
            }
        }

    }
}
