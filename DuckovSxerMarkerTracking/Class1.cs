using Duckov.MiniMaps;
using Duckov.MiniMaps.UI;
using Duckov.Modding;
using Duckov.Scenes;
using Duckov.UI;
using Duckov.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace DuckovSxerMarkerTracking
{
    public class SxerTrackData 
    {
        public Vector3 worldPos;

        public Vector3 inscreenWorldPos;

        public bool isShow = false;

        public GameObject label;
    }


    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        float showLength = 12f;
        void OnEnable()
        {
            LevelManager.OnAfterLevelInitialized += Testtt;
            PointsOfInterests.OnPointRegistered += UpdateListData;
            PointsOfInterests.OnPointUnregistered += UpdateListData;
            //MiniMapView.onClose += UpdateListData;
        }


        void OnDisable()
        {
            LevelManager.OnAfterLevelInitialized -= Testtt;
            //MiniMapView.onClose -= UpdateListData;
            PointsOfInterests.OnPointRegistered -= UpdateListData;
            PointsOfInterests.OnPointUnregistered -= UpdateListData;
        }

        void Update()
        {
            if (isTrack)
            {
                if(tracklist!=null && tracklist.Count > 0)
                {
                    for(int i = 0; i < tracklist.Count; i++)
                    {
                        //方向
                        Vector3 dir = tracklist[i].worldPos - LevelManager.Instance.MainCharacter.transform.position;
                        //距离
                        float dis = Vector3.Distance(tracklist[i].worldPos, LevelManager.Instance.MainCharacter.transform.position);

                        tracklist[i].isShow = dis >= showLength;

                        if (tracklist[i].isShow)
                        {
                            //显示坐标
                            tracklist[i].inscreenWorldPos = LevelManager.Instance.MainCharacter.transform.position + dir.normalized * showLength;

                            //坐标转换
                            Vector3 screenPos = LevelManager.Instance.GameCamera.renderCamera.WorldToScreenPoint(tracklist[i].inscreenWorldPos);

                            tracklist[i].label.transform.position = screenPos;
                        }
                        tracklist[i].label.SetActive(tracklist[i].isShow);

                    }
                  



                }
            }
            else
            {
                if (tracklist != null && tracklist.Count > 0)
                {
                    for (int i = 0; i < tracklist.Count; i++)
                    {
                        tracklist[i].isShow = false;
                        tracklist[i].label.SetActive(tracklist[i].isShow);
                    }
                }
            }
        }

        void Testtt()
        {
            

            //重置
            isTrack = false;
            tempLabel = null;
            //清理
            for(int i = 0; i < tracklist.Count; i++)
            {
                Destroy(tracklist[i].label);
            }
            tracklist.Clear();
            //生成ui
            CreateFuncUI();
            //获取追踪标签
            GetMarker();
        }

        Coroutine myCoroutine;

        IEnumerator WaitUIRegistered()
        {
            yield return new WaitForSeconds(0.2f);

            //重新获取标签
            for (int i = 0; i < tracklist.Count; i++)
            {
                Destroy(tracklist[i].label);
            }
            tracklist.Clear();
            //获取追踪标签
            GetMarker();
        }

        void UpdateListData(MonoBehaviour ui)
        {
            if (myCoroutine != null)
                StopCoroutine(myCoroutine);

            myCoroutine = StartCoroutine(WaitUIRegistered());
        }


        bool isTrack = false;
        GameObject tempLabel = null;
        void CreateFuncUI()
        {
            LevelManager levelmanager = LevelManager.Instance;
            if (levelmanager != null)
            {
                MapMarkerSettingsPanel tempmarkersetting = levelmanager.transform.GetComponentInChildren<MapMarkerSettingsPanel>(true);
                if (tempmarkersetting != null)
                {
                    
                    Transform iconsP = tempmarkersetting.transform.Find("Icons");
                    if (iconsP != null)
                    {
                        GameObject tempObj = iconsP.GetChild(0).gameObject;
                        tempLabel = GameObject.Instantiate(tempObj, tempmarkersetting.transform);
                        //样式修改
                        tempLabel.transform.SetSiblingIndex(2);//放在标记上方
                        tempLabel.transform.GetChild(0).gameObject.SetActive(false);//去掉框
                        tempLabel.transform.localScale = Vector3.one * 0.7f;//缩小
                        //按钮事件添加
                        tempLabel.GetComponent<Button>().onClick.AddListener(() => {
                            if (isTrack)
                            {
                                //关闭
                                isTrack = false;
                                tempLabel.GetComponent<Image>().color = Color.white;


                            }
                            else
                            {
                                //启用
                                isTrack = true;
                                tempLabel.GetComponent<Image>().color = Color.green;

                                UpdateListData(this);
                            }
                        });
                        tempLabel.SetActive(true);
                    }
                }
            }

        }

        List<SxerTrackData> tracklist = new List<SxerTrackData>();

        List<GameObject> trackShowLabel = new List<GameObject>();

        GameObject tempTrackPrefab = null;
        void GetMarker()
        {
            
            LevelManager levelmanager = LevelManager.Instance;
            if (levelmanager != null)
            {
                MiniMapDisplay mapDisplay = levelmanager.transform.GetComponentInChildren<MiniMapDisplay>(true);
                
                if (mapDisplay != null)
                {
                    
                    PointOfInterestEntry[] allPOI = mapDisplay.transform.GetComponentsInChildren<PointOfInterestEntry>();
                    
                    for (int i = 0; i < allPOI.Length; i++)
                    {
                        if (allPOI[i].gameObject.activeSelf)
                        {
                            MapMarkerPOI tempMapMarkerPOI = allPOI[i].Target.GetComponent<MapMarkerPOI>();
                            if (tempMapMarkerPOI)
                            {
                                if (tempMapMarkerPOI.Icon.name == "point_scan")//最后一个标签
                                {
                                    
                                    SxerTrackData tempdata = new SxerTrackData();
                                    tempdata.worldPos = tempMapMarkerPOI.transform.position;
                                    tracklist.Add(tempdata);
                                }
                            }
                        }
                      
                    }
                    
                }





                //找到hudcanvas
                HUDManager hudManager = levelmanager.transform.GetComponentInChildren<HUDManager>();
                
                if (hudManager != null)
                {
                    
                    //组件挂点
                    Transform sxerTracker = hudManager.transform.Find("SxerMarkerTracker");
                    if(sxerTracker == null)
                    {
                        GameObject ppp = new GameObject("SxerMarkerTracker");
                        ppp.transform.SetParent(hudManager.transform);
                        ppp.transform.localScale = Vector3.one;
                        sxerTracker = ppp.transform;
                    }


                    //预制对象
                    if (tempTrackPrefab == null)
                    {
                        tempTrackPrefab = CreatePrefab();
                    }
                   

                    if (sxerTracker != null && tempTrackPrefab!=null)
                    {
                        if (tracklist.Count > 0)
                        {
                            //创建对应数量的追踪标记
                            for(int i = 0; i < tracklist.Count; i++)
                            {
                                tracklist[i].label = GameObject.Instantiate(tempTrackPrefab, sxerTracker);
                            }

                        }
                    }
                }
            }


           
                
        }

       


        GameObject CreatePrefab()
        {
            
            AimMarker aim = LevelManager.Instance.transform.GetComponentInChildren<HUDManager>().transform.GetComponentInChildren<AimMarker>();
            if (aim != null)
            {
                Transform tempPrefab = aim.transform.Find("DistanceIndicator/Background/Image");
                if (tempPrefab != null)
                {
                    GameObject obj = GameObject.Instantiate(tempPrefab.gameObject);
                    obj.GetComponent<Image>().color = new Color(0f, 1f, 0f, 0.2f);
                    obj.SetActive(false);
                    return obj;
                }
            }
            return null;
        }



    }
}
