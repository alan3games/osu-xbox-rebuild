// Xbox NativeAOT compatibility layer.
#if XBOX
#nullable enable

using MessagePack;
using MessagePack.Formatters;
using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using osu.Game.Online.API;
using osu.Game.Online.Matchmaking;
using osu.Game.Online.Matchmaking.Events;
using osu.Game.Online.Matchmaking.Requests;
using osu.Game.Online.Matchmaking.Responses;
using osu.Game.Online.Metadata;
using osu.Game.Online.Multiplayer;
using osu.Game.Online.Multiplayer.Countdown;
using osu.Game.Online.Multiplayer.MatchTypes.Matchmaking;
using osu.Game.Online.Multiplayer.MatchTypes.RankedPlay;
using osu.Game.Online.Multiplayer.MatchTypes.TeamVersus;
using osu.Game.Online.RankedPlay;
using osu.Game.Online.Rooms;
using osu.Game.Online.Spectator;
using osu.Game.Users;
using osu.Game.Replays.Legacy;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Online
{
    internal static class XboxMessagePackTypeRegistry
    {
        private delegate void WriteValue(
            ref MessagePackWriter writer,
            object? value,
            MessagePackSerializerOptions options);

        private delegate object? ReadValue(
            ref MessagePackReader reader,
            MessagePackSerializerOptions options);

        private static readonly Dictionary<Type, WriteValue>
            writers = new();

        private static readonly Dictionary<Type, ReadValue>
            readers = new();

        // V18: Preserve concrete NativeAOT formatter constructors.
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(NullableFormatter<DailyChallengeInfo>))]
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(InterfaceEnumerableFormatter<APIMod>))]
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(InterfaceListFormatter2<MultiplayerRoomUser>))]
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(InterfaceListFormatter2<MultiplayerPlaylistItem>))]
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(InterfaceListFormatter2<MultiplayerCountdown>))]
        // V18-2B: Nested multiplayer and spectator collections.
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(ListFormatter<MultiplayerTeam>))]
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(DictionaryFormatter<int, RankedPlayUserInfo>))]
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(InterfaceListFormatter2<LegacyReplayFrame>))]
        [DynamicDependency(
            DynamicallyAccessedMemberTypes.PublicConstructors,
            typeof(DictionaryFormatter<HitResult, int>))]
        static XboxMessagePackTypeRegistry()
        {
            Register<BeatmapAvailability>();
            Register<BeatmapUpdates>();
            Register<ChangeSlotRequest>();
            Register<ChangeTeamRequest>();
            Register<CountdownStartedEvent>();
            Register<CountdownStoppedEvent>();
            Register<DailyChallengeInfo>();
            Register<DailyChallengeInfo?>();
            Register<ForceGameplayStartCountdown>();
            Register<FrameDataBundle>();
            Register<GameplayAbortReason>();
            Register<IEnumerable<APIMod>>();
            Register<APIMod>();
            Register<APIMod[]>();
            Register<List<APIMod>>();
            Register<MatchRoomState>();
            Register<MatchServerEvent>();
            Register<MatchStartCountdown>();
            Register<MatchUserRequest>();
            Register<MatchUserState>();
            Register<MatchmakingAcceptDuelRequest>();
            Register<MatchmakingAcceptDuelResponse>();
            Register<MatchmakingAvatarActionEvent>();
            Register<MatchmakingAvatarActionRequest>();
            Register<MatchmakingDuelIssuedParams>();
            Register<MatchmakingIssueDuelRequest>();
            Register<MatchmakingIssueDuelResponse>();
            Register<MatchmakingJoinLobbyRequest>();
            Register<MatchmakingJoinLobbyResponse>();
            Register<MatchmakingLobbyStatus>();
            Register<MatchmakingPoolType>();
            Register<MatchmakingPool[]>();
            Register<MatchmakingQueueStatus>();
            Register<MatchmakingQueueStatus.JoiningMatch>();
            Register<MatchmakingQueueStatus.MatchFound>();
            Register<MatchmakingQueueStatus.Searching>();
            Register<MatchmakingRoomInvitationParams>();
            Register<MatchmakingRoomState>();
            Register<MatchmakingStageCountdown>();
            Register<MultiplayerCountdown>();
            Register<MultiplayerPlaylistItem>();
            Register<MultiplayerPlaylistItemStats[]>();
            Register<MultiplayerRoom>();
            Register<MultiplayerRoomScoreSetEvent>();
            Register<MultiplayerRoomSettings>();
            Register<MultiplayerRoomState>();
            Register<MultiplayerRoomUser>();
            Register<MultiplayerUserState>();
            Register<RankedPlayCardHandReplayEvent>();
            Register<RankedPlayCardHandReplayRequest>();
            Register<RankedPlayCardItem>();
            Register<RankedPlayCardItem[]>();
            Register<RankedPlayRoomState>();
            Register<RankedPlayStageCountdown>();
            Register<TournamentCountdown>();
            Register<RollEvent>();
            Register<RollRequest>();
            Register<ServerShuttingDownCountdown>();
            Register<SetLockStateRequest>();
            Register<SpectatedUserState>();
            Register<SpectatorState>();
            Register<SpectatorUser[]>();
            Register<StandardMatchRoomState>();
            Register<StartMatchCountdownRequest>();
            Register<StopCountdownRequest>();
            Register<TeamVersusRoomState>();
            Register<TeamVersusUserState>();
            Register<UserActivity>();
            Register<UserActivity.ChoosingBeatmap>();
            Register<UserActivity.EditingBeatmap>();
            Register<UserActivity.InDailyChallengeLobby>();
            Register<UserActivity.InLobby>();
            Register<UserActivity.InMultiplayerGame>();
            Register<UserActivity.InPlaylistGame>();
            Register<UserActivity.InSoloGame>();
            Register<UserActivity.ModdingBeatmap>();
            Register<UserActivity.PlayingDailyChallenge>();
            Register<UserActivity.SearchingForLobby>();
            Register<UserActivity.SpectatingMultiplayerGame>();
            Register<UserActivity.SpectatingUser>();
            Register<UserActivity.TestingBeatmap>();
            Register<UserActivity.WatchingReplay>();
            Register<UserPresence>();
            Register<UserPresence?>();
            Register<UserStatus>();
            Register<UserStatus?>();
            Register<bool>();
            Register<byte>();
            Register<byte[]>();
            Register<decimal>();
            Register<double>();
            Register<float>();
            Register<int>();
            Register<int?>();
            Register<int[]>();
            Register<long>();
            Register<long?>();
            Register<long[]>();
            Register<short>();
            Register<string>();
            Register<string[]>();
            Register<uint>();
            Register<ulong>();
        }

        private static void Register<T>()
        {
            writers[typeof(T)] = Write<T>;
            readers[typeof(T)] = Read<T>;
        }

        private static void Write<T>(
            ref MessagePackWriter writer,
            object? value,
            MessagePackSerializerOptions options)
        {
            try
            {
                MessagePackSerializer.Serialize<T>(
                    ref writer, (T)value!, options);
            }
            catch (Exception ex)
            {
                osu.Framework.Logging.Logger.Log(
                    $"V18 MESSAGEPACK WRITE FAILED: {typeof(T).FullName}",
                    "network");

                for (Exception? cause = ex;
                     cause != null;
                     cause = cause.InnerException)
                {
                    osu.Framework.Logging.Logger.Log(
                        $"V18 MESSAGEPACK CAUSE: {cause.GetType().FullName}: {cause.Message}",
                        "network");
                }

                throw;
            }
        }

        private static object? Read<T>(
            ref MessagePackReader reader,
            MessagePackSerializerOptions options)
        {
            try
            {
                return MessagePackSerializer.Deserialize<T>(
                    ref reader, options);
            }
            catch (Exception ex)
            {
                osu.Framework.Logging.Logger.Log(
                    $"V18 MESSAGEPACK READ FAILED: {typeof(T).FullName}",
                    "network");

                for (Exception? cause = ex;
                     cause != null;
                     cause = cause.InnerException)
                {
                    osu.Framework.Logging.Logger.Log(
                        $"V18 MESSAGEPACK CAUSE: {cause.GetType().FullName}: {cause.Message}",
                        "network");
                }

                throw;
            }
        }

        internal static void Serialize(
            ref MessagePackWriter writer,
            object? value,
            MessagePackSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNil();
                return;
            }

            Type type = value.GetType();

            if (value is IEnumerable<APIMod> mods)
            {
                Write<IEnumerable<APIMod>>(
                    ref writer, mods, options);
                return;
            }

            if (!writers.TryGetValue(type, out var write))
                throw new NotSupportedException(
                    $"Xbox MessagePack: unregistered type {type}");

            write(ref writer, value, options);
        }

        internal static object? Deserialize(
            Type type,
            ref MessagePackReader reader,
            MessagePackSerializerOptions options)
        {
            if (!readers.TryGetValue(type, out var read))
                throw new NotSupportedException(
                    $"Xbox MessagePack: unregistered type {type}");

            return read(ref reader, options);
        }
    }
}
#endif
