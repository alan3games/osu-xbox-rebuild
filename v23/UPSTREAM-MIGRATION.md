# V23 client migration - stage 1

Upstream target: 2026.1117.0-lazer (078f5a226368e62fd2974f8eb167303b41d71cab).
Comparison reference: b77b028f9a0256ce23b94ef7eb916648641553e7 (2026-10-28); closest inspected reference, not proven original base.
Only v23/osu-aot source and this report were changed. Original V22 and packaging identities are untouched.
Client file integration is complete for the selected upstream delta; local framework compatibility and Xbox runtime tests remain pending.

## Direct upstream changes (155)
- osu.Android.props
- osu.Desktop/osu.Desktop.csproj
- osu.Game.Rulesets.Catch.Tests/TestSceneLegacyBeatmapSkin.cs
- osu.Game.Rulesets.Osu.Tests/TestSceneLegacyBeatmapSkin.cs
- osu.Game.Rulesets.Osu/UI/Cursor/OsuCursor.cs
- osu.Game.Rulesets.Taiko.Tests/TestSceneDrumTouchInputArea.cs
- osu.Game.Rulesets.Taiko/Configuration/TaikoRulesetConfigManager.cs
- osu.Game.Rulesets.Taiko/TaikoSettingsSubsection.cs
- osu.Game.Rulesets.Taiko/UI/DrumTouchInputArea.cs
- osu.Game.Tests/Database/BeatmapImporterTests.cs
- osu.Game.Tests/Resources/Archives/modified-argon-20261109.osk
- osu.Game.Tests/Resources/Archives/modified-classic-20261028.osk
- osu.Game.Tests/Resources/Archives/modified-classic-20261113.osk
- osu.Game.Tests/Skins/IO/ImportSkinTest.cs
- osu.Game.Tests/Skins/LegacySkinDecoderTest.cs
- osu.Game.Tests/Skins/SkinDeserialisationTest.cs
- osu.Game.Tests/Skins/SkinnableContainerTest.cs
- osu.Game.Tests/Skins/TestSceneSkinConfigurationLookup.cs
- osu.Game.Tests/Visual/Editing/TestSceneColoursSection.cs
- osu.Game.Tests/Visual/Editing/TestSceneTimelineBlueprintContainer.cs
- osu.Game.Tests/Visual/Gameplay/TestSceneReplayPlayer.cs
- osu.Game.Tests/Visual/Gameplay/TestSceneSkinEditor.cs
- osu.Game.Tests/Visual/Gameplay/TestSceneSpectator.cs
- osu.Game.Tests/Visual/Matchmaking/TestSceneMatchmakingQueueScreen.cs
- osu.Game.Tests/Visual/Multiplayer/QueueModeTestScene.cs
- osu.Game.Tests/Visual/Multiplayer/TestSceneMultiplayer.cs
- osu.Game.Tests/Visual/Multiplayer/TestSceneTeamVersus.cs
- osu.Game.Tests/Visual/Navigation/TestSceneBeatmapEditorNavigation.cs
- osu.Game.Tests/Visual/Navigation/TestSceneChangeAndUseGameplayBindings.cs
- osu.Game.Tests/Visual/Navigation/TestSceneScreenNavigation.cs
- osu.Game.Tests/Visual/Online/TestSceneDrawableChannel.cs
- osu.Game.Tests/Visual/Online/TestSceneStandAloneChatDisplay.cs
- osu.Game.Tests/Visual/Online/TestSceneUserProfileOverlay.cs
- osu.Game.Tests/Visual/Online/TestSceneWikiMarkdownContainer.cs
- osu.Game.Tests/Visual/Playlists/TestScenePlaylistsLoungeSubScreen.cs
- osu.Game.Tests/Visual/RankedPlay/TestSceneCompactDivisionBadge.cs
- osu.Game.Tests/Visual/RankedPlay/TestSceneDivisionBadge.cs
- osu.Game.Tests/Visual/RankedPlay/TestSceneResultsScreen.cs
- osu.Game.Tests/Visual/Ranking/TestSceneUserTagControl.cs
- osu.Game.Tests/Visual/RankingV2/TestSceneExtendedBeatmapInfoPanel.cs
- osu.Game.Tests/Visual/RankingV2/TestSceneExtendedPlayerInfoPanel.cs
- osu.Game.Tests/Visual/RankingV2/TestSceneExtendedScoreInfoPanel.cs
- osu.Game.Tests/Visual/RankingV2/TestSceneSoloResultsScreenV2.cs
- osu.Game.Tests/Visual/UserInterface/TestSceneDeleteLocalScore.cs
- osu.Game.Tests/Visual/UserInterface/TestSceneScreenFooter.cs
- osu.Game/Beatmaps/Formats/Decoder.cs
- osu.Game/Beatmaps/Formats/LegacyBeatmapDecoder.cs
- osu.Game/Beatmaps/Formats/LegacyStoryboardDecoder.cs
- osu.Game/Collections/CollectionFilterMenuItem.cs
- osu.Game/Graphics/Containers/Markdown/Footnotes/OsuMarkdownFootnoteLink.cs
- osu.Game/Graphics/OsuIcon.cs
- osu.Game/Graphics/UserInterface/HotkeyDisplay.cs
- osu.Game/Localisation/CollectionsStrings.cs
- osu.Game/Localisation/CommonStrings.cs
- osu.Game/Localisation/DebugSettingsStrings.cs
- osu.Game/Localisation/EditorStrings.cs
- osu.Game/Localisation/GeneralSettingsStrings.cs
- osu.Game/Localisation/GlobalActionKeyBindingStrings.cs
- osu.Game/Localisation/MaintenanceSettingsStrings.cs
- osu.Game/Localisation/NotificationsStrings.cs
- osu.Game/Localisation/ResultsScreenStrings.cs
- osu.Game/Localisation/RulesetSettingsStrings.cs
- osu.Game/Localisation/SongSelectStrings.cs
- osu.Game/Online/API/APIAccess.cs
- osu.Game/Online/API/IAPIProvider.cs
- osu.Game/Online/API/Requests/GetTeamRequest.cs
- osu.Game/Online/API/Requests/Responses/APITeam.cs
- osu.Game/Online/API/Requests/Responses/APITeamStatistics.cs
- osu.Game/Online/Matchmaking/MatchmakingUserStats.cs
- osu.Game/Online/Spectator/SpectatorClient.cs
- osu.Game/Overlays/Chat/ChatLine.cs
- osu.Game/Overlays/FirstRunSetup/ScreenImportFromStable.cs
- osu.Game/Overlays/Login/LoginPanel.cs
- osu.Game/Overlays/Mods/ModFooterInformationDisplay.cs
- osu.Game/Overlays/Mods/ModPresetPanel.cs
- osu.Game/Overlays/Mods/ModSelectFooterContent.cs
- osu.Game/Overlays/Mods/RankingInformationDisplay.cs
- osu.Game/Overlays/Notifications/OutageNotification.cs
- osu.Game/Overlays/Notifications/ScoreSubmissionFailureNotification.cs
- osu.Game/Overlays/Profile/Header/Components/TotalPlayTime.cs
- osu.Game/Overlays/Settings/Sections/General/InstallationSettings.cs
- osu.Game/Overlays/Settings/Sections/General/QuickActionSettings.cs
- osu.Game/Overlays/Settings/Sections/Input/BindingSettings.cs
- osu.Game/Overlays/Settings/Sections/Maintenance/GeneralSettings.cs
- osu.Game/Overlays/Settings/Sections/SkinSection.cs
- osu.Game/Overlays/SkinEditor/SkinBlueprintContainer.cs
- osu.Game/Overlays/SkinEditor/SkinComponentToolbox.cs
- osu.Game/Overlays/SkinEditor/SkinEditor.cs
- osu.Game/Overlays/SkinEditor/SkinEditorOverlay.cs
- osu.Game/Overlays/SkinEditor/SkinSelectionHandler.cs
- osu.Game/Overlays/SkinEditor/SkinSelectionRotationHandler.cs
- osu.Game/Overlays/SkinEditor/SkinSelectionScaleHandler.cs
- osu.Game/Screens/Edit/Compose/Components/Timeline/Timeline.cs
- osu.Game/Screens/Edit/Compose/Components/Timeline/TimelineEffectChangeDisplay.cs
- osu.Game/Screens/Edit/Compose/Components/Timeline/TimelineTimingChangeDisplay.cs
- osu.Game/Screens/Edit/Editor.cs
- osu.Game/Screens/Edit/Setup/ColoursSection.cs
- osu.Game/Screens/Footer/ScreenFooter.cs
- osu.Game/Screens/OnlinePlay/DrawableRoomPlaylistItem.cs
- osu.Game/Screens/OnlinePlay/Lounge/LoungeRoomPanel.cs
- osu.Game/Screens/OnlinePlay/Matchmaking/Queue/PoolSelector.cs
- osu.Game/Screens/OnlinePlay/Matchmaking/Queue/QueueController.cs
- osu.Game/Screens/OnlinePlay/Matchmaking/Queue/ScreenQueue.cs
- osu.Game/Screens/OnlinePlay/Matchmaking/RankedPlay/Components/CompactDivisionBadge.cs
- osu.Game/Screens/OnlinePlay/Matchmaking/RankedPlay/Components/DivisionBadge.cs
- osu.Game/Screens/OnlinePlay/Matchmaking/RankedPlay/ResultsScreen.MainPanel.cs
- osu.Game/Screens/OnlinePlay/OnlinePlayFreestyleSelect.cs
- osu.Game/Screens/Play/HUD/ReplaySettingsOverlay.cs
- osu.Game/Screens/Play/SubmittingPlayer.cs
- osu.Game/Screens/Ranking/CollectionPopover.cs
- osu.Game/Screens/Ranking/UserTagControl.cs
- osu.Game/Screens/RankingV2/Argon/ArgonBeatmapInfoPanel.cs
- osu.Game/Screens/RankingV2/Argon/ArgonPlayerInfoPanel.cs
- osu.Game/Screens/RankingV2/Argon/ArgonResultsFooter.cs
- osu.Game/Screens/RankingV2/Argon/ArgonScoreRankDisplay.cs
- osu.Game/Screens/RankingV2/Argon/ArgonScoreStatisticsGrid.cs
- osu.Game/Screens/RankingV2/Argon/ArgonTotalScorePanel.cs
- osu.Game/Screens/RankingV2/Extended/BeatmapInfoPanel.cs
- osu.Game/Screens/RankingV2/Extended/PlayerInfoPanel.cs
- osu.Game/Screens/RankingV2/Extended/ScoreInfoPanel.cs
- osu.Game/Screens/RankingV2/Extended/StatisticValue.cs
- osu.Game/Screens/RankingV2/IResultsScreenV2.cs
- osu.Game/Screens/RankingV2/Legacy/LegacyOnlineRankingButton.cs
- osu.Game/Screens/RankingV2/Legacy/LegacyRankingBackgroundOverlay.cs
- osu.Game/Screens/RankingV2/Legacy/LegacyRankingButton.cs
- osu.Game/Screens/RankingV2/Legacy/LegacyRankingGrade.cs
- osu.Game/Screens/RankingV2/Legacy/LegacyRankingHealthGraph.cs
- osu.Game/Screens/RankingV2/Legacy/LegacyRankingPanel.cs
- osu.Game/Screens/RankingV2/Legacy/LegacyRankingPerfectIndicator.cs
- osu.Game/Screens/RankingV2/SoloResultsScreenV2.cs
- osu.Game/Screens/Select/FilterControl.ScopedBeatmapSetDisplay.cs
- osu.Game/Screens/Select/FooterButtonOptions.Popover.cs
- osu.Game/Screens/Select/PanelBeatmapSet.cs
- osu.Game/Screens/Select/SoloSongSelect.cs
- osu.Game/Screens/Select/SongSelect.cs
- osu.Game/Skinning/ArgonSkin.cs
- osu.Game/Skinning/Components/BeatmapAttributeText.cs
- osu.Game/Skinning/Components/ScoreAttributeText.cs
- osu.Game/Skinning/DefaultLegacySkin.cs
- osu.Game/Skinning/GlobalSkinnableContainers.cs
- osu.Game/Skinning/IAnimatableSkinnable.cs
- osu.Game/Skinning/ISerialisableDrawable.cs
- osu.Game/Skinning/LegacySkin.cs
- osu.Game/Skinning/LegacySkinDecoder.cs
- osu.Game/Skinning/RetroSkin.cs
- osu.Game/Skinning/SerialisableDrawableExtensions.cs
- osu.Game/Skinning/Skin.cs
- osu.Game/Skinning/SkinConfiguration.cs
- osu.Game/Skinning/SkinManager.cs
- osu.Game/Skinning/SkinnableContainer.cs
- osu.Game/Teams/ITeam.cs
- osu.Game/Tests/Beatmaps/LegacyBeatmapSkinColourTest.cs
- osu.Game/Tests/Visual/ScreenTestScene.cs
- osu.Game/Utils/SentryLogger.cs
- osu.iOS.props

## Clean three-way merges (3)
- osu.Game/Online/API/DummyAPIAccess.cs
- osu.Game/OsuGame.cs
- osu.Game/OsuGameBase.cs

## Manual integration (1)
- osu.Game/osu.Game.csproj: updated ppy.osu.Game.Resources to 2026.1112.1, preserving the local Xbox framework reference, source generator, and conditional Xbox exclusions. Official framework target is 2026.1117.0; local framework compatibility is not yet verified.

## Pending manual integration (0)

## Excluded upstream development metadata (2)
- .github/workflows/_diffcalc_processor.yml
- .github/workflows/sentry-release.yml

No APPX was built or published. No online or audio latency tests were performed.
