// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class LyraEditor : ModuleRules
{
    public LyraEditor(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicIncludePaths.AddRange(
            new string[] {
                "LyraEditor"
            }
        );

        PrivateIncludePaths.AddRange(
            new string[] {
            }
        );

        PublicDependencyModuleNames.AddRange(
            new string[] {
	            
	            // UE 基础类型（字符串、容器等）。
	            "Core",
	            
	            // UObject 系统（反射、序列化）。
	            "CoreUObject",
	            
	            // 引擎核心功能（材质、粒子等）。
	            "Engine",
	            
	            // Lyra 游戏本身的运行时模块（依赖游戏逻辑）。
	            "LyraGame",
            }
        );

        PrivateDependencyModuleNames.AddRange(
            new string[] {
	            // 输入设备（键盘、鼠标）支持。
	            "InputCore",
	            
	            // UE 的 UI 框架（编辑器界面元素）。
	            "Slate",
                "SlateCore",
            }
        );

    }
}
