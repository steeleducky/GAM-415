// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class TalyxSteele_GAM415 : ModuleRules
{
	public TalyxSteele_GAM415(ReadOnlyTargetRules Target) : base(Target)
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
			"Slate",
			"Niagara",
			"ProceduralMeshComponent"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"TalyxSteele_GAM415",
			"TalyxSteele_GAM415/Variant_Horror",
			"TalyxSteele_GAM415/Variant_Horror/UI",
			"TalyxSteele_GAM415/Variant_Shooter",
			"TalyxSteele_GAM415/Variant_Shooter/AI",
			"TalyxSteele_GAM415/Variant_Shooter/UI",
			"TalyxSteele_GAM415/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
