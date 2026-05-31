// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class KKUETestProject : ModuleRules
{
	public KKUETestProject(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"KKUETestProject",
			"KKUETestProject/Variant_Platforming",
			"KKUETestProject/Variant_Platforming/Animation",
			"KKUETestProject/Variant_Combat",
			"KKUETestProject/Variant_Combat/AI",
			"KKUETestProject/Variant_Combat/Animation",
			"KKUETestProject/Variant_Combat/Gameplay",
			"KKUETestProject/Variant_Combat/Interfaces",
			"KKUETestProject/Variant_Combat/UI",
			"KKUETestProject/Variant_SideScrolling",
			"KKUETestProject/Variant_SideScrolling/AI",
			"KKUETestProject/Variant_SideScrolling/Gameplay",
			"KKUETestProject/Variant_SideScrolling/Interfaces",
			"KKUETestProject/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
