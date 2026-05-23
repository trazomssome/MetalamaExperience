using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LogAspect.Aspect;

namespace LogAspect.ViewModels
{
    internal partial class MainWindowViewModel : ObservableObject
    {
        [Log]
        [RelayCommand]
        void Click()
        {
            throw new Exception("이걸 모르고 여태까지 반복 코드를 남겼다니");
        }
    }
}
