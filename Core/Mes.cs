using Mes.Core.Extension;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

using System.Text.RegularExpressions;
using System.Text.Unicode;

namespace Mes.Core;

public class Mes
    :ICountDialogueWords
    ,IExportDaihonText
    ,IJsonSerialize
    ,IExportMesText
    ,IExportCSV
    ,IChatStyleExtention
    ,IGameBookExtention
    ,ITemplateEngine

{
    public MesHeader header{get; set;}
    public MesBody body{get; set;}

    [JsonIgnore]
    internal MesConfig config;

    //public Mes(): this("", ref new MesConfig());

    public Mes(string MesText, ref MesConfig conf)
    {
        //ヘッダーデリミタでの分離
        this.config = conf;
        var text = new Regex(config.header_delimiter).Split(MesText, 2);
   
        if (text.Length == 1)
        {
            //ヘッダーなし
            this.header = new MesHeader();
            this.body = new MesBody(text[0], in this.config);
        }else
        {
            //ヘッダーあり
            this.header = new MesHeader(text[0], ref this.config);
            this.body = new MesBody(text[1], in this.config);
        }
    }

    public IEnumerable<MesPiece> GetMesPieces()
    {
        foreach (var section in this.body.sections)
        {
            foreach(var piece in section.pieces)
            {
                yield return piece;
            }
        }
    }

    //public Dictionary<string, int> CountDialogueWithCharactor(char[] ignore_char) => DialogueTextCount.GetDialogueTextCount(this, ignore_char);

    public string ToJson(bool WriteIndented = true) => JsonSerialize.ToJson<Mes>(this, WriteIndented);
    public byte[] SerializeToUtf8Bytes()
    {
        return JsonSerializer.SerializeToUtf8Bytes(this);
    }

    public Dictionary<string, int> CountDialogueWithCharactor(char[] ignore_char) => DialogueTextCount.GetDialogueTextCount(this, ignore_char);
    public Dictionary<string, int> CountDialogueWithCharactor() => DialogueTextCount.GetDialogueTextCount(this, []);

}

/// ジェネリクスでJSONは各種型をJSON出力できるようにする
/// 