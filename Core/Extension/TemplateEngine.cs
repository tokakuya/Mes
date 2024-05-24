using RazorEngine;
using RazorEngine.Configuration;
using RazorEngine.Templating;
using RazorEngine.Text;

namespace Mes.Core.Extension;

public interface ITemplateEngine {

    public MesHeader header { get; set; }
    public MesBody body { get; set; }
    public IEnumerable<MesPiece> GetMesPieces();
    public string ExportTextFromRazorTemplate(string razorTemplateText) => ExportTemplateEngineExtension.ExportTextFromRazorTemplate(this, razorTemplateText);
}

public static class ExportTemplateEngineExtension {
    

    public static string ExportTextFromRazorTemplate(this ITemplateEngine mes, string razorTemplateText){
        //var config = new TemplateServiceConfiguration();
        //config.EncodedStringFactory = new RawStringFactory();
        //var service = RazorEngineService.Create(config);
        //Engine.Razor = service;
        var result = Engine.Razor.RunCompile(razorTemplateText, "myRazorTemplate", typeof(Mes), mes);

        return result;
    }

}