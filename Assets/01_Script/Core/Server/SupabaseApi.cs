using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;

// Supabase에 바로 접속해 테이블을 읽는 정적 클래스
public static class SupabaseApi
{
    // 테이블의 모든 행을 받는다. T는 테이블의 한 행과 짝지은 클래스
    public static async UniTask<List<T>> GetAllAsync<T>() where T : BaseModel, new()
    {
        // 접속한 클라이언트를 만든다
        Client client = await ConnectAsync();

        // T가 가리키는 테이블의 행을 모두 받는다
        var response = await client.From<T>().Get();
        return response.Models;
    }

    private static async UniTask<Client> ConnectAsync()
    {
        // .env의 「이름=값」 줄을 딕셔너리로 읽는다
        // shortcut: .env는 빌드에 들어가지 않아 에디터에서만 동작한다, 2-Tier로 출시하려면 RLS를 켜고 읽는 방식을 바꾼다
        Dictionary<string, string> env = File.ReadLines(".env")
            .Select(line => line.Split('=', 2))
            .Where(pair => pair.Length == 2)
            .ToDictionary(pair => pair[0].Trim(), pair => pair[1].Trim());

        // 주소와 공개 키로 접속한다
        Client client = new Client(env["SUPABASE_URL"], env["SUPABASE_PUBLISHABLE_KEY"]);
        await client.InitializeAsync();
        return client;
    }
}
