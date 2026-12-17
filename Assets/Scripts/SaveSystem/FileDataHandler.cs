using System;
using System.IO;
using System.Linq;
using UnityEngine;

public class FileDataHandler
{
    private string fullPath;
    private string encrypt = "fzzwqzabc";
    private bool isEncrypt;
    public FileDataHandler(string filePath,string fileName, bool isEncrypt)
    {
        fullPath = Path.Combine(filePath, fileName);
        Debug.Log(fullPath);
        this.isEncrypt = isEncrypt;
    }
    public void SaveData(GameData gameData)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            string dataToSave=JsonUtility.ToJson(gameData);
            if(isEncrypt)   dataToSave=EncryptData(dataToSave);
            using (FileStream stream=new FileStream(fullPath,FileMode.Create))
            {
                using (StreamWriter write=new StreamWriter(stream))
                {
                    write.Write(dataToSave);
                }
            }
        }
        catch(Exception e) 
        {
            Debug.Log("文件存储失败:" + fullPath + "\n" + e);
        }
    }
    public GameData LoadData()
    {
        GameData gameData = null;
        string dataToRead="";
        try
        {
            using (FileStream stream = new FileStream(fullPath,FileMode.Open))
            {
                using (StreamReader reader = new StreamReader(stream))
                {
                    dataToRead=reader.ReadToEnd();
                }
            }
            if(isEncrypt)   dataToRead=EncryptData(dataToRead);
            gameData = JsonUtility.FromJson<GameData>(dataToRead);
            
        }
        catch(Exception e)
        {
            Debug.Log("加载文件错误:" + fullPath + "\n" + e);
        }
        return gameData;
    }

    public void DeleteData()
    {
        if(File.Exists(fullPath))
            { File.Delete(fullPath); }
    }

    private string EncryptData(string dataToEncrypt)
    {
        string encryptedData = "";
        for(int i = 0; i < dataToEncrypt.Length; i++)
        {
            encryptedData += (char)(dataToEncrypt[i]^encrypt[i%encrypt.Length]);
        }
        return encryptedData;
    }
}