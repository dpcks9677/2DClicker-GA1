using System;
using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 저장하고 불러오는 저장소. 키 앞에 이메일을 붙여 계정마다 따로 저장한다
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 키 앞에 붙일 로그인한 계정의 이메일
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 것인지 알 수 없으므로 만들 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(Upgrade upgrade)
    {
        // 업그레이드 종류별 키에 레벨을 저장한다
        PlayerPrefs.SetInt(GetKey(upgrade.Type), upgrade.Level);

        // 디스크에 바로 기록한다
        PlayerPrefs.Save();
    }

    public int LoadLevel(UpgradeType type)
    {
        Debug.Log("업그레이드 데이터 로드중....");


        // 저장된 레벨을 읽는다 (없으면 0). 범위 보정은 호출하는 쪽이 한다
        return PlayerPrefs.GetInt(GetKey(type), 0);
    }

    private string GetKey(UpgradeType type)
    {
        // 예: user@example.com_Upgrade_ClickFlat
        return $"{_email}_{KeyPrefix}{type}";
    }
}
