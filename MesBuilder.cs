namespace Mes;

using Mes.Core;
using Mes.DoFlat;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.IO;

public interface IFlatter
{
    public MesBuilder DoFlat(MesBuilder builder);
}


/// <summary>
/// Builderをユーザが拡張したい場合は拡張メソッドで加工してください
/// </summary>
public class MesBuilder
{
    internal MesConfig MesConfig;
    public string RawText = "";

    /* セッター */
    public MesBuilder SetRawText(string text)
    {
        this.RawText = text.Replace("\r\n","\n").Replace("\r", "\n");
        return this;
    }

    public MesBuilder SetRawText(Func<string,string> flatter)
    {
        this.RawText = flatter(this.RawText);
        return this;
    }

    public MesBuilder SetMesConfig(MesConfig config)
    {
        this.MesConfig = config;
        return this;
    }

    /* コンストラクター */
    public MesBuilder(string rawText): this(rawText, new MesConfig()){}
    public MesBuilder(string rawText, MesConfig config)
    {
        SetRawText(rawText);
        string headline = new StringReader(this.RawText).ReadLine() ?? "";
        this.MesConfig = config;
        // 1. ヘッダーデリミタの取得と設定
        this.MesConfig.header_delimiter = this.GetHeaderDelimiter(headline);

    }
    public Mes Build(bool skipDoFlat = false)
    {
        //if (!skipDoFlat) DoFlat();
        return new Mes(this.RawText, ref MesConfig);
    }

    /// <summary>Alias of Build() </summary>
    public Mes Run(bool skipDoFlat = false) => this.Build(); 
    /// <summary>Alias of Build() </summary>
    public Mes Parse(bool skipDoFlat = false) => this.Build();

    public void DoFlat(){
        // using Mes.DoFlat Extension Methods.
        this.DoFlat_Blocks();
        this.DoFlat_DeleteCommentout();
        this.DoFlat_HashiraToComment();
        this.DoFlat_Dialogue();
    }

    public void printMesConfig(){
        System.Console.Out.WriteLine(System.Text.Json.JsonSerializer.Serialize(this.MesConfig));
    }

    private string GetHeaderDelimiter(string headerText, string matchReg = @"\$header_delimiter\s*=(?<value>.*)"){
        Match varNameMatch = new Regex(matchReg).Match(headerText);
        if (varNameMatch.Success)
        {
            //TODO:リファクタ
            var value = varNameMatch.Groups["value"].Value;
            return value;
        }
        else return this.MesConfig.header_delimiter;
    }
}

