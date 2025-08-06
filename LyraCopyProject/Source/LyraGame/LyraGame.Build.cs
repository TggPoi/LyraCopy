// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class LyraGame : ModuleRules
{
    public LyraGame(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicIncludePaths.AddRange(
            new string[] {
                "LyraGame"
            }
        );

        PrivateIncludePaths.AddRange(
            new string[] {
            }
        );

        PublicDependencyModuleNames.AddRange(
            new string[] {
				
				// UE 基础类型和反射系统。
				"Core",
                "CoreUObject",
				
				// 引擎核心（Actor、关卡、渲染等）。
				"Engine",
				
				//
				"InputCore",
				
				// 
				"EnhancedInput"
				

	

            }
        );

        PrivateDependencyModuleNames.AddRange(
            new string[] {
				
            }
        );


    }
}
