using System.Diagnostics;
using System.Collections.Generic;

namespace BlazorDemos.Components
{
    public partial class App
    {
        private bool isNET11_0 { get; set; }
        private bool isNET10_0 { get; set; }
        private bool isNET9_0 { get; set; }
        private bool isNET8_0 { get; set; }
        private bool isRELEASE { get; set; }
        private bool isSTAGING { get; set; }
        private bool isDEBUG { get; set; }

#if NET8_0
        protected Dictionary<string, string> Assets { get; } = new()
        {
            { "Blazor_Server_Demos_NET9.styles.css", "Blazor_Server_Demos_NET9.styles.css" },
            { "Blazor_Server_Demos_NET10.styles.css", "Blazor_Server_Demos_NET10.styles.css" },
            { "Blazor_Server_Demos_NET11.styles.css", "Blazor_Server_Demos_NET11.styles.css" }
        };
#endif

        private string AccessibilityScriptPath => isNET8_0
            ? BlazorDemos.Shared.SampleService.AssetsPath + "scripts/accessibility/accessibility.js"
            : Assets[BlazorDemos.Shared.SampleService.AssetsPath + "scripts/accessibility/accessibility.js"];

        protected override void OnInitialized()
        {
#if NET11_0
         isNET11_0 = true;
#endif
#if NET10_0
         isNET10_0 = true;
#endif
#if NET9_0
        isNET9_0 = true;
#endif
#if NET8_0
        isNET8_0 = true;
#endif
#if DEBUG
            isDEBUG = true;
#endif
#if RELEASE
        isRELEASE = true;
#endif
#if STAGING
            isSTAGING = true;
#endif

        }
    }
}