using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;

// 07_Data의 출석 보상 CSV(day,type,amount)를 읽어 AttendanceRewardTable 에셋(SO)을 채우는 에디터 메뉴. CSV를 고친 뒤 메뉴를 눌러 SO에 반영한다.
public static class AttendanceRewardTableCsvImporter
{
    private const string CsvPath = "Assets/07_Data/AttendanceRewardTable.csv";
    private const string TablePath = "Assets/07_Data/AttendanceRewardTable.asset";
    private const string Header = "day,type,amount";

    [MenuItem("CapybaraClicker/출석 보상 CSV를 SO에 반영")]
    private static void Import()
    {
        // 1. CSV와 SO 에셋을 불러온다.
        TextAsset csv = AssetDatabase.LoadAssetAtPath<TextAsset>(CsvPath);
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(TablePath);
        if (csv == null || table == null)
        {
            Debug.LogError($"출석 보상 CSV나 SO 에셋을 찾지 못했습니다: {CsvPath}, {TablePath}");
            return;
        }

        // 2. CSV를 읽고 검사한다. 잘못된 곳이 있으면 SO를 고치지 않는다.
        List<AttendanceRewardDTO> rewards;
        try
        {
            rewards = Parse(csv.text);
            AttendanceRewardTable.ToCurrencies(rewards);
        }
        catch (ArgumentException exception)
        {
            Debug.LogError($"출석 보상 CSV가 잘못되어 SO를 바꾸지 않았습니다: {exception.Message}");
            return;
        }

        // 3. SO의 보상 목록을 일차 순서대로 덮어쓴다. 필드가 private이므로 SerializedObject로 쓴다.
        SerializedObject serializedTable = new SerializedObject(table);
        SerializedProperty list = serializedTable.FindProperty("_rewards");
        list.arraySize = rewards.Count;
        for (int i = 0; i < rewards.Count; i++)
        {
            SerializedProperty item = list.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("_type").enumValueIndex = (int)Enum.Parse<CurrencyType>(rewards[i].type);
            item.FindPropertyRelative("_amount").doubleValue = rewards[i].amount;
        }

        // 4. 저장한다. ApplyModifiedProperties가 Undo 기록도 남긴다.
        serializedTable.ApplyModifiedProperties();
        AssetDatabase.SaveAssetIfDirty(table);
        Debug.Log($"출석 보상 CSV를 SO에 반영했습니다: {rewards.Count}칸");
    }

    // CSV 글을 일차 순서로 놓은 보상 목록으로 바꾼다. 형식이 틀리면 ArgumentException을 던진다.
    public static List<AttendanceRewardDTO> Parse(string text)
    {
        // 빈 줄을 빼고 줄마다 나눈다.
        string[] lines = text.Replace("\r", "").Split('\n').Where(line => line.Trim().Length > 0).ToArray();
        if (lines.Length == 0 || lines[0].Trim() != Header)
        {
            throw new ArgumentException($"첫 줄은 \"{Header}\"여야 합니다.");
        }

        // 둘째 줄부터 한 줄에 보상 하나를 읽는다.
        List<AttendanceRewardDTO> rewards = new List<AttendanceRewardDTO>();
        for (int i = 1; i < lines.Length; i++)
        {
            string[] cells = lines[i].Split(',');
            if (cells.Length != 3
                || !int.TryParse(cells[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int day)
                || !int.TryParse(cells[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int amount))
            {
                throw new ArgumentException($"{i + 1}번째 줄을 읽지 못했습니다: {lines[i]}");
            }

            rewards.Add(new AttendanceRewardDTO { day = day, type = cells[1].Trim(), amount = amount });
        }

        // 일차가 1부터 빠짐없이 한 번씩 있어야 한다.
        List<AttendanceRewardDTO> ordered = rewards.OrderBy(reward => reward.day).ToList();
        for (int i = 0; i < ordered.Count; i++)
        {
            if (ordered[i].day != i + 1)
            {
                throw new ArgumentException($"일차는 1부터 빠짐없이 한 번씩 있어야 합니다. {i + 1}일차가 없거나 겹칩니다.");
            }
        }

        return ordered;
    }
}
