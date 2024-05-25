using System.Linq;
using System.Text.RegularExpressions;

namespace Mes.Core;

public record MesBody
    :ICountDialogueWords
{
    public MesSection[] sections{get; set;}

    public MesBody(string MesBodyText): this(MesBodyText, new MesConfig()){}

    public MesBody(string MesBodyText, in MesConfig conf)
    {
        //this.sections = getSectionText(MesBodyText, conf).Select(v => new MesSection(v, conf)).ToArray();
        this.sections = GetSections(MesBodyText, in conf);
    }
    public MesBody()
    {
        this.sections = Array.Empty<MesSection>();
    }

    private static MesSection[] GetSections(string MesBodyText, in MesConfig conf)
    {
        
        var _conf = conf; //C# 12ではin引数を直接ラムダ式の中の変数に使えないため
        //Console.WriteLine(MesBodyText);
        var result = new Regex($"(^{_conf.section_delimiter}|\n{_conf.section_delimiter})")
            .Split("\n"+MesBodyText)
            .Where(v => _conf.section_delimiter != v.Trim() && v.Trim() != "")
            //.AsParallel() //NOTE: ここのパラレルはあってもなくてもそんなに影響ないっぽい
            .Select(text => {
                StringReader sr = new StringReader(text);
                string sectionName = sr.ReadLine() ?? "";
                string pieceText = sr.ReadToEnd();
                return new MesSection(pieceText, sectionName.Trim(), _conf);
            }).ToArray();
        return result;
    }
    private static string[] GetSectionText(string MesBodyText, ref readonly MesConfig conf)
    {
        //TODO:セクションの名前を取得できるようにする。
        return MesBodyText.Split(conf.section_delimiter).Where(v => v.Trim() != "").ToArray();
    }


    public Dictionary<string, int> CountDialogueWithCharactor(char[] ignore_char) => DialogueTextCount.GetDialogueTextCount(this, ignore_char);
    public Dictionary<string, int> CountDialogueWithCharactor() => DialogueTextCount.GetDialogueTextCount(this, new char[]{});

    public string ToJson(bool WriteIndented = true) => this.ToJson<MesBody>(WriteIndented);

}

