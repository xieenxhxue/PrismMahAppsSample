# PrismMahAppsSample

forked from [steve600/PrismMahAppsSample] (https://github.com/steve600/PrismMahAppsSample)

```
1.Prism
2.MahApps.Metro
3.Unity
4.WPFLocalizeExtension
5.NLog
```

## Update
Update .NET Framework 4.5.2
### branch prism6
git branch prism6
Update NuGet-Packages
- Prism 6.3.0
- Unity 4.0.1
- Nlog  5.3.4
- WPFLocalizeExtension 3.10.0
- XAMLMarkupExtensions 2.1.3
- MahApp.Metro 1.2.4
- MahApps.Metro.Resources 0.6.1


Update  
```
xmlns:prism="http://www.codeplex.com/prism"
xmlns:lex="http://wpflocalizeextension.codeplex.com"
```
to 
```
xmlns:prism="http://prismlibrary.com/"
xmlns:lex="https://github.com/XAMLMarkupExtensions/WPFLocalizationExtension"
```

### branch prism7
git branch prism7
Add NuGet-Packages
- System.ValueTuple 4.5.0
- System.Threading.Tasks.Extensions 4.5.2
- System.Runtime.CompilerServices.Unsafe 4.5.2
- Unity.Abstractions 5.11.1
- Unity.Container 5.11.1

Update NuGet-Packages
- Prism.Core 7.2.0.1422
- Prism.Wpf  7.2.0.1422
- CommonServiceLocator 2.0.4
- Unity 5.11.1

namespace changed
```
Microsoft.Practices.ServiceLocation
Microsoft.Practices.Unity
```
to
```
CommonServiceLocator
Unity
```

Prism.Modularity.IModule interface changed 
```
Initialize
```
to Implemented
``` 
RegisterTypes(IContainerRegistry containerRegistry);
OnInitialized(IContainerProvider containerProvider);
```

remove 
``` 
Bootstrapper.cs
```

``` App.cs
    public partial class App
    {
        protected override void OnStartup(StartupEventArgs e)
        {
           base.OnStartup(e);
           Bootstrapper bootstrapper = new Bootstrapper();
           bootstrapper.Run();
       }
    }
```
to 
``` App.cs implemented PrismApplication

    public partial class App:PrismApplication
    {
        protected override Window CreateShell()
        {
           return base.Container.Resolve<MainWindow>();
        }
    }
```


``` App.xaml
<Application x:Class="PrismMahAppsSample.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:local="clr-namespace:PrismMahAppsSample">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>

                <!-- Custom-Styles -->
                <ResourceDictionary Source="/PrismMahAppsSample.Styling;component/LookAndFeel.xaml"/>

                <!-- MahApps-Styles -->
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Controls.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Fonts.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Colors.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Accents/Blue.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Accents/BaseLight.xaml" />

                <!-- ModernUI-Icons -->
                <ResourceDictionary Source="/Resources/Icons.xaml" />

            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>

```


``` App.xaml
<prism:PrismApplication x:Class="PrismMahAppsSample.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:prism="http://prismlibrary.com/"
             xmlns:local="clr-namespace:PrismMahAppsSample">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>

                <!-- Custom-Styles -->
                <ResourceDictionary Source="/PrismMahAppsSample.Styling;component/LookAndFeel.xaml"/>

                <!-- MahApps-Styles -->
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Controls.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Fonts.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Colors.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Accents/Blue.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Accents/BaseLight.xaml" />

                <!-- ModernUI-Icons -->
                <ResourceDictionary Source="/Resources/Icons.xaml" />

            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</prism:PrismApplication>

```

## master branch
### update prism8
Update .NET Framework 4.8.0

1.Add NuGet-Packages

- Microsoft.Xaml.Behaviors.Wpf.1.1.161
- MahApps.Metro.IconPacks.Core  6.2.1
- MahApps.Metro.IconPacks.Modern 6.2.1

2.Update NuGet-Packages
- Prism 8.1.97
- CommonServiceLocator 2.0.7
- Unity.Abstractions 5.11.10
- Unity.Container 5.11.11
- MahApps.Metro 2.4.11
- MahApps.Metro.IconPacks.Core 6.2.1
- MahApps.Metro.IconPacks.Modern 6.2.1
- NLog 6.2.2

3.remove NuGet-Packages
- MahApps.Metro.Resources 0.6.1
- System.Windows.Interactivity.dll
- CommonServiceLocator

4 update Prism to marjor 8
```
ContainerLocator.Current.Resolve<T>
```
to
```
ServiceLocator.Current.GetInstance<T>
ContainerLocator.Container.Resolve<T>
```
```
xmlns:i="http://schemas.microsoft.com/expression/2010/interactivity"
```
to
```
xmlns:i="http://schemas.microsoft.com/xaml/behaviors" 
```

5.update App.xaml MahApps.Metro 2.0.0

``` 
<prism:PrismApplication x:Class="PrismMahAppsSample.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:prism="http://prismlibrary.com/"
             xmlns:local="clr-namespace:PrismMahAppsSample">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>

                <!-- Custom-Styles -->
                <ResourceDictionary Source="/PrismMahAppsSample.Styling;component/LookAndFeel.xaml"/>

                <!-- MahApps.Metro resource dictionaries. Make sure that all file names are Case Sensitive! -->
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Controls.xaml" />
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Fonts.xaml" />
                <!-- Theme setting -->
                <ResourceDictionary Source="pack://application:,,,/MahApps.Metro;component/Styles/Themes/Light.Blue.xaml" />

                <!-- ModernUI-Icons -->
                <ResourceDictionary Source="/Resources/Icons.xaml" />

            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</prism:PrismApplication>

```

6.Microsoft.Xaml.Behaviors.Wpf replace of System.Windows.Interactivity.dll

```
<Window x:Class="PrismMahAppsSample.Shell.Views.MainWindow"
xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
xmlns:i="clr-namespace:System.Windows.Interactivity;assembly=System.Windows.Interactivity">
 <Grid>
        <Button Content="Execute Command" Height="30" VerticalAlignment="Top">
            <i:Interaction.Triggers>
                <i:EventTrigger EventName="Click">
                    <i:InvokeCommandAction Command="{Binding ExecuteCommand}"/>
                </i:EventTrigger>
            </i:Interaction.Triggers>
        </Button>
        <TextBox Text="{Binding StatusMessage}" Height="35" VerticalAlignment="Bottom"/>
        <TextBox Height="35" Text="{Binding InputText,UpdateSourceTrigger=PropertyChanged}" >
            <i:Interaction.Triggers>
                <i:EventTrigger EventName="TextChanged">
                    <i:InvokeCommandAction 
                    Command="{Binding TextChangedCommand}"/>
                </i:EventTrigger>
            </i:Interaction.Triggers>
        </TextBox>
    </Grid>
</Window>
```
to
```

<Window x:Class="PrismMahAppsSample.Shell.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:i="http://schemas.microsoft.com/xaml/behaviors"
        xmlns:local="clr-namespace:PrismMahAppsSample.Shell.Views"
        mc:Ignorable="d"
        Title="MainWindow" Height="450" Width="800">
    <Grid>
        <Button Content="Execute Command" Height="30" VerticalAlignment="Top">
            <i:Interaction.Triggers>
                <i:EventTrigger EventName="Click">
                    <i:InvokeCommandAction Command="{Binding ExecuteCommand}"/>
                </i:EventTrigger>
            </i:Interaction.Triggers>
        </Button>
        <TextBox Text="{Binding StatusMessage}" Height="35" VerticalAlignment="Bottom"/>
        <TextBox Height="35" Text="{Binding InputText,UpdateSourceTrigger=PropertyChanged}" >
            <i:Interaction.Triggers>
                <i:EventTrigger EventName="TextChanged">
                    <i:InvokeCommandAction 
                    Command="{Binding TextChangedCommand}"/>
                </i:EventTrigger>
            </i:Interaction.Triggers>
        </TextBox>
    </Grid>
</Window>
```
7.MahApps.Metro.IconPacks.Modern

```
<Window x:Class="PrismMahAppsSample.Shell.Views.MainWindow"
xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
xmlns:iconPacks = "http://metro.mahapps.com/winfx/xaml/iconpacks"
xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
xmlns:i="http://schemas.microsoft.com/xaml/behaviors">
 <Grid>
 <iconPacks:Modern Kind="ArrowDropLeftFill" />
 <iconPacks:Modern Kind="ArrowDropRightFill" />
        <Button Content="Execute Command" Height="30" VerticalAlignment="Top">
            <i:Interaction.Triggers>
                <i:EventTrigger EventName="Click">
                    <i:InvokeCommandAction Command="{Binding ExecuteCommand}"/>
                </i:EventTrigger>
            </i:Interaction.Triggers>
        </Button>
        <TextBox Text="{Binding StatusMessage}" Height="35" VerticalAlignment="Bottom"/>
        <TextBox Height="35" Text="{Binding InputText,UpdateSourceTrigger=PropertyChanged}" >
            <i:Interaction.Triggers>
                <i:EventTrigger EventName="TextChanged">
                    <i:InvokeCommandAction 
                    Command="{Binding TextChangedCommand}"/>
                </i:EventTrigger>
            </i:Interaction.Triggers>
        </TextBox>
    </Grid>
</Window>
```

8.WPFLocalizeExtension.3.0 

```
<Window x:Class="PrismMahAppsSample.Shell.Views.MainWindow"
xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
xmlns:lex="https://github.com/XAMLMarkupExtensions/WPFLocalizationExtension"
lex:LocalizeDictionary.DesignCulture="en-US"
lex:ResxLocalizationProvider.DefaultAssembly="PrismMahAppsSample.Shell"
lex:ResxLocalizationProvider.DefaultDictionary="Resources.Strings"
xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
xmlns:i="http://schemas.microsoft.com/xaml/behaviors">
 <Grid>
 <Button  Content="{lex:Loc T_ADD}"> Resx include   KEY T_ADD 
  <Button x:Name="UpdateBtn"  Content="{lex:Loc}" >Resx include  KEY UPDATEBTN_CONTENT 
  <Button  Content="{lex:Loc PrismMahAppsSample.Shell:Resources.Strings:T_ADD}">
 </Grid>
</Window>
```

```
xmlns:lex="http://wpflocalizeextension.codeplex.com"
```
to
```
xmlns:lex="https://github.com/XAMLMarkupExtensions/WPFLocalizationExtension"
```
``` csharp
 WPFLocalizeExtension.Engine.LocalizeDictionary.Instance.Culture = System.Globalization.CultureInfo.GetCultureInfo("zh-CN");
 //Instance is ResxLocalizationProvider
```
