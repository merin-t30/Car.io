using UnityEngine;
using System;
using System.Xml;
using System.IO;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

[ExecuteInEditMode]
[Serializable]

public class NamePicker : MonoBehaviour
{
    public static  List<string> EnemyNames = new List<string>();
    public static bool namesPicked = false;
    public Slider slider;
    private void Start()
    {
        //TextAsset textAsset = (TextAsset)Resources.Load("test123");
        //XmlDocument xmldoc = new XmlDocument();
        //Debug.LogError(textAsset.text);
        //writeXml(Application.persistentDataPath, xmldoc);
        TextAsset m_XmlTextAsset = (TextAsset)Resources.Load("EnemyNames", typeof(TextAsset));
        XmlDocument m_xmlDoc = NamePicker.loadXml(m_XmlTextAsset);
       //
        /*private*/ /*static*/ string m_XmlTextAssetPath = Application.dataPath.ToString() + "/resources/EnemyNames.xml";
         CreateNameArray(m_XmlTextAsset.text);//prince
        //NamePicker.writeXml(m_XmlTextAssetPath, m_xmlDoc);
    }
    public static XmlDocument loadXml(TextAsset xmlFile)
    {
        MemoryStream assetStream = new MemoryStream(xmlFile.bytes);
        XmlReader reader = XmlReader.Create(assetStream);
        XmlDocument xmlDoc = new XmlDocument();
        try
        {
            xmlDoc.Load(reader);
        }
        catch (Exception ex)
        {
            //Debug.Log("Error loading " + xmlFile.name + ":\n" + ex);
        }
        finally
        {
           // Debug.Log(xmlFile.name + " loaded");
        }

        return xmlDoc;
    }
    void CreateNameArray(string s)
    {
        int j = 0;
        bool flag = true;
        string temp = null;
        for(int i=0;i<s.Length; i++)
        {
            //if (s.Length % 1000 == 0)
            //{ yield return new WaitForEndOfFrame();
            //    Debug.Log("ssssssssssssssssssssssss");
            //}
            //if (s[i].ToString() == "//n"||s[i].ToString() =="/n")
            //    Debug.Log("new Line formed");
            //if(s[i].ToString()=="/0")
            //{

            //}
           // Debug.Log(i);
            //Debug.LogError(s[i]);
            if (!(string.IsNullOrWhiteSpace(s[i].ToString()) /* string.IsNullOrEmpty(s[i].ToString())*/)/*s[i] != '\0'*/)
            {
                //Debug.Log("j=" + j);
                //EnemyNames[j] = EnemyNames[j] + s[i];
                temp = temp + s[i];
                //Debug.Log(s[i]);
                flag = true;
            }
            else
            {
                if (flag == false)
                {
                    EnemyNames.Add(temp);
                    temp = null;
                    j++;
                  
                }
                flag = false;
               // Debug.Log("kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk");
            }
        }
        // Debug.LogError("enemyname.count=" + EnemyNames.Count);
        slider.value = 0.5f;
       // Debug.Log("enemyname.count=" + EnemyNames.Count);
        namesPicked = true;
    }
    //public static void writeXml(string filepath, XmlDocument xmlDoc)
    //{
    //    Debug.LogError("public static void writeXml(string filepath, XmlDocument xmlDoc)");
    //    if (File.Exists(filepath))
    //    {
    //        GameObject.Find("test123").GetComponent<Text>().text = "123";
    //        Debug.LogError("File.Exists(filepath)");
    //        using (TextWriter sw = new StreamWriter(filepath, false, System.Text.Encoding.UTF8)) //Set encoding
    //        {
    //            xmlDoc.Save(sw);
    //            Debug.LogError(sw);
    //            GameObject.Find("test123").GetComponent<Text>().text = "456";
    //        }
    //    }
    //}
}
