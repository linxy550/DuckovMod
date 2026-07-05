using Duckov.Scenes;
using System;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace DuckovSxerQianFen
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        void Update()
        {
            //迁坟
            if (Input.GetKeyDown(KeyCode.Q) && Input.GetKeyDown(KeyCode.F))
            {
                //当前场景index
                int sceneIndex = SceneManager.GetActiveScene().buildIndex;

                //场景挂盒子的父物体
                Transform tempP = MultiSceneCore.Instance.GetSetActiveWithSceneParent(sceneIndex);
                if (tempP != null)
                {
                    InteractableLootbox[] ttlist = tempP.GetComponentsInChildren<InteractableLootbox>();
                    if (ttlist.Length > 0)
                    {
                        //迁坟到角色位置
                        ttlist[0].transform.position = LevelManager.Instance.MainCharacter.transform.position + new Vector3(0, 0.1f, 0);
                    }
                }
            }


            if (Input.GetKeyDown(KeyCode.M) && Input.GetKeyDown(KeyCode.N))
            {
     


            }
        }
    }
}
