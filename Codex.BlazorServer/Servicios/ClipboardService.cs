namespace CPM.Codex.BlazorServer.Servicios
{
    using Microsoft.JSInterop;

    /// <summary>
    /// dfdf.
    /// </summary>
    public sealed class ClipboardService : IClipboardService
    {
        /// <summary>
        /// sdww.
        /// </summary>
        private readonly IJSRuntime js;

        /// <summary>
        /// sdfdfd.
        /// </summary>
        /// <param name="js">yjyj.</param>
        public ClipboardService(IJSRuntime js) => this.js = js;

        /// <summary>
        /// sdfdsf.
        /// </summary>
        /// <param name="text">eeee.</param>
        /// <returns>aacc.</returns>
        public Task CopyTextAsync(string text) =>
            js.InvokeVoidAsync("navigator.clipboard.writeText", text).AsTask();
    }
}
