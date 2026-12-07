using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 업그레이드 레벨을 PlayerPrefs에 문자열로 저장하고 읽는 일반 클래스.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 모든 키 앞에 붙여 계정마다 저장 자리를 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 계정을 나눌 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 키에 붙일 이메일을 기억한다.
        _email = email;
    }

    public int LoadLevel(UpgradeType type)
    {
        // 저장된 문자열을 읽는다. 없으면 빈 문자열이다.
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 정수로 읽히지 않거나 음수이면 0을 돌려준다.
        if (!int.TryParse(saved, NumberStyles.Integer, CultureInfo.InvariantCulture, out int level) || level < 0)
        {
            return 0;
        }

        return level;
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 문화권과 무관한 문자열로 바꿔 저장한다.
        PlayerPrefs.SetString(GetKey(type), level.ToString(CultureInfo.InvariantCulture));

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 계정과 업그레이드 종류마다 다른 PlayerPrefs 키({이메일}_Upgrade_{종류})를 만드는 유일한 곳.
    private string GetKey(UpgradeType type)
    {
        return _email + "_" + KeyPrefix + type;
    }
}
