using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

[ExecuteInEditMode]
public class PathManager : MonoBehaviour
{
	public enum PathEnum
	{
		Path = 0,
		Point = 1,
		Rect = 2
	}

	[NonSerialized]
	public string[] m_sOptions = new string[3] { "Path", "Point", "Rect" };

	public GameObject[] m_arrSaveList;

	public string m_sSavePath;

	private void Awake()
	{
		if (base.transform.name != "PathManager")
		{
			base.transform.name = "PathManager";
		}
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		base.transform.position = Vector3.zero;
		base.transform.eulerAngles = Vector3.zero;
	}

	public void Create(string sPathName, PathEnum type)
	{
		if (sPathName.Length < 1)
		{
			return;
		}
		switch (type)
		{
		case PathEnum.Path:
		{
			Transform transform3 = base.transform.Find("PathList");
			if (transform3 == null)
			{
				transform3 = new GameObject("PathList").transform;
				transform3.parent = base.transform;
			}
			else if (transform3.Find(sPathName) != null)
			{
				break;
			}
			GameObject gameObject3 = new GameObject(sPathName);
			gameObject3.transform.parent = transform3;
			gameObject3.AddComponent<CPathPara>();
			gameObject3.AddComponent<PathPointMaker>();
			break;
		}
		case PathEnum.Point:
		{
			Transform transform2 = base.transform.Find("PointList");
			if (transform2 == null)
			{
				transform2 = new GameObject("PointList").transform;
				transform2.parent = base.transform;
			}
			else if (transform2.Find(sPathName) != null)
			{
				break;
			}
			GameObject gameObject2 = new GameObject(sPathName);
			gameObject2.transform.parent = transform2;
			gameObject2.AddComponent<CSinglePara>();
			gameObject2.AddComponent<PathSingleMaker>();
			break;
		}
		case PathEnum.Rect:
		{
			Transform transform = base.transform.Find("RectList");
			if (transform == null)
			{
				transform = new GameObject("RectList").transform;
				transform.parent = base.transform;
			}
			else if (transform.Find(sPathName) != null)
			{
				break;
			}
			GameObject gameObject = new GameObject(sPathName);
			gameObject.transform.parent = transform;
			gameObject.AddComponent<CRectPara>();
			gameObject.AddComponent<PathRectMaker>();
			break;
		}
		}
	}

	public void SaveXml()
	{
		if (m_sSavePath.Length < 2 || m_arrSaveList.Length < 1)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		List<List<int>> list2 = new List<List<int>>();
		List<List<int>> list3 = new List<List<int>>();
		List<CRect> list4 = new List<CRect>();
		CRect cRect = null;
		CRect cRect2 = null;
		List<Vector3> list5 = new List<Vector3>();
		for (int i = 0; i < m_arrSaveList.Length; i++)
		{
			List<int> list6 = new List<int>();
			CPathPara component = m_arrSaveList[i].GetComponent<CPathPara>();
			if (component != null && component.m_ltPoint != null)
			{
				foreach (Transform item in component.m_ltPoint)
				{
					list.Add(item.transform.position);
					list6.Add(list.Count - 1);
				}
				if (m_arrSaveList[i].name.IndexOf("Dog") != -1)
				{
					list3.Add(list6);
				}
				else
				{
					list2.Add(list6);
				}
			}
			CRectPara component2 = m_arrSaveList[i].GetComponent<CRectPara>();
			if (component2 != null && component2.m_ltRect != null)
			{
				foreach (Transform item2 in component2.m_ltRect)
				{
					CRect component3 = item2.GetComponent<CRect>();
					if (!(component3 == null))
					{
						if (m_arrSaveList[i].name.IndexOf("Start") != -1)
						{
							list4.Add(component3);
						}
						if (m_arrSaveList[i].name.IndexOf("Finally") != -1)
						{
							cRect = component3;
						}
						if (m_arrSaveList[i].name.IndexOf("Mine") != -1)
						{
							cRect2 = component3;
						}
					}
				}
			}
			CSinglePara component4 = m_arrSaveList[i].GetComponent<CSinglePara>();
			if (!(component4 != null) || component4.m_ltPoint == null)
			{
				continue;
			}
			foreach (Transform item3 in component4.m_ltPoint)
			{
				if (m_arrSaveList[i].name.IndexOf("OilCan") != -1)
				{
					list5.Add(item3.position);
				}
			}
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode newChild = xmlDocument.CreateXmlDeclaration("1.0", "GBK", "no");
		xmlDocument.AppendChild(newChild);
		XmlElement xmlElement = xmlDocument.CreateElement("WayPoint");
		xmlDocument.AppendChild(xmlElement);
		for (int j = 0; j < list.Count; j++)
		{
			XmlElement xmlElement2 = xmlDocument.CreateElement("Point");
			xmlElement2.SetAttribute("id", j.ToString());
			xmlElement2.SetAttribute("pos", list[j].x.ToString("f2") + "," + list[j].z.ToString("f2"));
			xmlElement.AppendChild(xmlElement2);
		}
		XmlElement xmlElement3 = xmlDocument.CreateElement("Path");
		xmlElement3.SetAttribute("id", "1");
		for (int k = 0; k < list2.Count; k++)
		{
			XmlElement xmlElement4 = xmlDocument.CreateElement("node");
			xmlElement4.SetAttribute("id", k.ToString());
			string text = string.Empty;
			for (int l = 0; l < list2[k].Count; l++)
			{
				text = ((l != 0) ? (text + "," + list2[k][l]) : list2[k][l].ToString());
			}
			xmlElement4.SetAttribute("path", text);
			xmlElement3.AppendChild(xmlElement4);
		}
		xmlElement.AppendChild(xmlElement3);
		XmlElement xmlElement5 = xmlDocument.CreateElement("Path");
		xmlElement5.SetAttribute("id", "2");
		for (int m = 0; m < list3.Count; m++)
		{
			XmlElement xmlElement6 = xmlDocument.CreateElement("node");
			xmlElement6.SetAttribute("id", m.ToString());
			string text2 = string.Empty;
			for (int n = 0; n < list3[m].Count; n++)
			{
				text2 = ((n != 0) ? (text2 + "," + list3[m][n]) : list3[m][n].ToString());
			}
			xmlElement6.SetAttribute("path", text2);
			xmlElement5.AppendChild(xmlElement6);
		}
		xmlElement.AppendChild(xmlElement5);
		for (int num = 0; num < list4.Count; num++)
		{
			XmlElement xmlElement7 = xmlDocument.CreateElement("StartZone");
			xmlElement7.SetAttribute("id", (num + 1).ToString());
			float widthX = list4[num].WidthX;
			float widthZ = list4[num].WidthZ;
			float num2 = list4[num].transform.position.x - widthX / 2f;
			float num3 = list4[num].transform.position.z - widthZ / 2f;
			string value = num2.ToString("f2") + "," + num3.ToString("f2") + "," + widthX.ToString("f2") + "," + widthZ.ToString("f2");
			xmlElement7.SetAttribute("rect", value);
			xmlElement.AppendChild(xmlElement7);
		}
		if (cRect != null)
		{
			XmlElement xmlElement8 = xmlDocument.CreateElement("FinallyZone");
			float widthX2 = cRect.WidthX;
			float widthZ2 = cRect.WidthZ;
			float num4 = cRect.transform.position.x - widthX2 / 2f;
			float num5 = cRect.transform.position.z - widthZ2 / 2f;
			string value2 = num4.ToString("f2") + "," + num5.ToString("f2") + "," + widthX2.ToString("f2") + "," + widthZ2.ToString("f2");
			xmlElement8.SetAttribute("rect", value2);
			xmlElement.AppendChild(xmlElement8);
		}
		if (cRect2 != null)
		{
			XmlElement xmlElement9 = xmlDocument.CreateElement("MineZone");
			float widthX3 = cRect2.WidthX;
			float widthZ3 = cRect2.WidthZ;
			float num6 = cRect2.transform.position.x - widthX3 / 2f;
			float num7 = cRect2.transform.position.z - widthZ3 / 2f;
			string value3 = num6.ToString("f2") + "," + num7.ToString("f2") + "," + widthX3.ToString("f2") + "," + widthZ3.ToString("f2");
			xmlElement9.SetAttribute("rect", value3);
			xmlElement.AppendChild(xmlElement9);
		}
		for (int num8 = 0; num8 < list5.Count; num8++)
		{
			XmlElement xmlElement10 = xmlDocument.CreateElement("OilCan");
			xmlElement10.SetAttribute("id", num8.ToString());
			xmlElement10.SetAttribute("pos", list5[num8].x.ToString("f2") + "," + list5[num8].z.ToString("f2"));
			xmlElement.AppendChild(xmlElement10);
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num9 = m_sSavePath.LastIndexOf("/");
		if (num9 != -1)
		{
			empty2 = m_sSavePath.Substring(0, num9);
			empty = m_sSavePath.Substring(num9 + 1, m_sSavePath.Length - num9 - 1);
			if (empty2[0] == '/')
			{
				empty2 = empty2.Substring(1, empty2.Length - 1);
			}
			Debug.Log("filepath = " + empty2);
			empty2 = Utils.SavePath() + "/" + empty2;
		}
		else
		{
			empty = m_sSavePath;
			empty2 = Utils.SavePath();
		}
		Debug.Log("filename = " + empty);
		if (!Directory.Exists(empty2))
		{
			Directory.CreateDirectory(empty2);
		}
		empty2 = empty2 + "/" + empty;
		xmlDocument.Save(empty2);
	}
}
