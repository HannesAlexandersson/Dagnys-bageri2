using System;
using Client.Enums;
using Client.Interfaces;
using Client.ViewModels;

namespace Client.Factories;

public class PageViewFactory(Func<PageViewsEnum, ViewModelBase> pageFactory) : IPageViewFactory
{
    private readonly Func<PageViewsEnum, ViewModelBase> _pageFactory = pageFactory;

    public ViewModelBase LoadPageViewModel(PageViewsEnum page)
    {
        return _pageFactory.Invoke(page);
    }
}
