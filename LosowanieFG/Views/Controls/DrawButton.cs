using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;

namespace LosowanieFG.Views.Controls
{
    public class DrawButton : Button
    {
        public DrawButton()
        {
            Clicked += (s, e) =>
            {

                this.ScaleTo(0.9, 50).ContinueWith(_ =>
                {
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await this.ScaleTo(1, 50);
                    });
                });
            };
        }
    }
}
