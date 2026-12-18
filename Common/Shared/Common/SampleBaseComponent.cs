using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace BlazorDemos.Shared
{
    /// <summary>
    /// A base component to perform common functionalities.
    /// </summary>
    public class SampleBaseComponent: ComponentBase
    {
        [Inject]
        protected SampleService SampleService { get; set; }
        protected bool isNET11_0 { get; set; }
        protected bool isNET10_0 { get; set; }
        protected bool isNET8_0 { get; set; }
        protected bool isRELEASE { get; set; }
        protected bool isSTAGING { get; set; }
        protected bool isDEBUG { get; set; }
        protected bool isSERVER { get; set; }
        protected bool isWASM { get; set; }
        protected override void OnInitialized()
        {
#if NET11_0
            isNET11_0 = true;
#endif
#if NET10_0
            isNET10_0 = true;
#endif
#if NET8_0
        isNET8_0 = true;
#endif
#if SERVER
            isSERVER = true;
#endif
#if WASM
         isWASM = true;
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

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
         }
    }
}
