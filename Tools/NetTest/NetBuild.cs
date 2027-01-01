using UnityEditor; using UnityEngine;
public static class NetBuild {
  public static void Run(){
    PlayerSettings.fullScreenMode=FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=720; PlayerSettings.resizableWindow=true;
    var r=BuildPipeline.BuildPlayer(new[]{"Assets/Sahara/Sahara.unity"},"Build/VTS.exe",BuildTarget.StandaloneWindows64,BuildOptions.Development);
    Debug.Log("NETBUILD "+r.summary.result+" errors "+r.summary.totalErrors); EditorApplication.Exit(r.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1);
  }
}
