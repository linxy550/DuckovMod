using Duckov;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI.ProceduralImage;

namespace DuckovSxerAttackCD
{
    //对原ActionProgressHUD的模仿，省的再自己写ui工具
    public class SxerActionProgressHUD: MonoBehaviour
    {
        float progressTime = -1;
        private float targetAlpha = 0f;
        


        public ProceduralImage fillImage;//进度条ui组件
        public CanvasGroup parentCanvasGroup;//所在ui组父物体
        public GameObject stopIndicator;//取消的ui物体
        

        Coroutine myCoroutine;
        IEnumerator View()
        {
            float addTime = 0;
            float fillCount = 0;
            while (true)
            {
                yield return null;

                addTime += Time.deltaTime;

                fillCount = addTime / progressTime;

                //是否显示
                targetAlpha = 1f;
                if (fillCount >= 1f)
                {
                    targetAlpha = 0f;
                    if (parentCanvasGroup != null)
                        parentCanvasGroup.alpha = 0;
                    yield break;
                }

                if (parentCanvasGroup != null)
                    parentCanvasGroup.alpha = Mathf.MoveTowards(parentCanvasGroup.alpha, targetAlpha, 8f * Time.deltaTime);
                

                //进度
                if (fillImage != null)
                    fillImage.fillAmount = fillCount;



            }





        }
        public void ShowProgress(float showTime)
        {
            if (myCoroutine != null)
                StopCoroutine(myCoroutine);
            progressTime = showTime;//显示时间(进度)
            myCoroutine = StartCoroutine(View());
        }



    }
}
