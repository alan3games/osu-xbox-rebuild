// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

#nullable disable

using System;
using osu.Game.Users;
using osu.Game.Online.RankedPlay;
using osu.Game.Online.Multiplayer.MatchTypes.TeamVersus;
using osu.Game.Online.Multiplayer.MatchTypes.RankedPlay;
using osu.Game.Online.Multiplayer.MatchTypes.Matchmaking;
using osu.Game.Online.Multiplayer.Countdown;
using osu.Game.Online.Multiplayer;
using osu.Game.Online.Matchmaking.Events;
using osu.Game.Online.Matchmaking;
using System.Collections.Generic;
using System.Linq;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Resolvers;
#if XBOX
using osu.Game.Online.API;
using osu.Game.Online.Metadata;
using osu.Game.Online.Rooms;
using osu.Game.Replays.Legacy;
using osu.Game.Rulesets.Scoring;
#endif


namespace osu.Game.Online
{
    /// <summary>
    /// Handles SignalR being unable to comprehend [Union] types correctly by redirecting to a known base (union) type.
    /// See https://github.com/dotnet/aspnetcore/issues/7298.
    /// </summary>
    public class SignalRUnionWorkaroundResolver : IFormatterResolver
    {
        public static readonly MessagePackSerializerOptions OPTIONS =
            MessagePackSerializerOptions.Standard.WithResolver(new SignalRUnionWorkaroundResolver());

        private static readonly IReadOnlyDictionary<Type, IMessagePackFormatter> formatter_map = createFormatterMap();

        private static IReadOnlyDictionary<Type, IMessagePackFormatter> createFormatterMap()
        {
#if XBOX
            return new Dictionary<Type, IMessagePackFormatter>
            {
                // V19: Explicit NativeAOT formatters.
                [typeof(DailyChallengeInfo?)] = new NullableFormatter<DailyChallengeInfo>(),
                [typeof(IEnumerable<APIMod>)] = new InterfaceEnumerableFormatter<APIMod>(),
                [typeof(IList<MultiplayerRoomUser>)] = new InterfaceListFormatter2<MultiplayerRoomUser>(),
                [typeof(IList<MultiplayerPlaylistItem>)] = new InterfaceListFormatter2<MultiplayerPlaylistItem>(),
                [typeof(IList<MultiplayerCountdown>)] = new InterfaceListFormatter2<MultiplayerCountdown>(),
                [typeof(List<MultiplayerTeam>)] = new ListFormatter<MultiplayerTeam>(),
                [typeof(Dictionary<int, RankedPlayUserInfo>)] = new DictionaryFormatter<int, RankedPlayUserInfo>(),
                [typeof(IList<LegacyReplayFrame>)] = new InterfaceListFormatter2<LegacyReplayFrame>(),
                [typeof(Dictionary<HitResult, int>)] = new DictionaryFormatter<HitResult, int>(),

                [typeof(ChangeSlotRequest)] = new TypeRedirectingFormatter<ChangeSlotRequest, MatchUserRequest>(),
                [typeof(ChangeTeamRequest)] = new TypeRedirectingFormatter<ChangeTeamRequest, MatchUserRequest>(),
                [typeof(StartMatchCountdownRequest)] = new TypeRedirectingFormatter<StartMatchCountdownRequest, MatchUserRequest>(),
                [typeof(StopCountdownRequest)] = new TypeRedirectingFormatter<StopCountdownRequest, MatchUserRequest>(),
                [typeof(SetLockStateRequest)] = new TypeRedirectingFormatter<SetLockStateRequest, MatchUserRequest>(),
                [typeof(RollRequest)] = new TypeRedirectingFormatter<RollRequest, MatchUserRequest>(),
                [typeof(CountdownStartedEvent)] = new TypeRedirectingFormatter<CountdownStartedEvent, MatchServerEvent>(),
                [typeof(CountdownStoppedEvent)] = new TypeRedirectingFormatter<CountdownStoppedEvent, MatchServerEvent>(),
                [typeof(RollEvent)] = new TypeRedirectingFormatter<RollEvent, MatchServerEvent>(),
                [typeof(StandardMatchRoomState)] = new TypeRedirectingFormatter<StandardMatchRoomState, MatchRoomState>(),
                [typeof(TeamVersusRoomState)] = new TypeRedirectingFormatter<TeamVersusRoomState, MatchRoomState>(),
                [typeof(TeamVersusUserState)] = new TypeRedirectingFormatter<TeamVersusUserState, MatchUserState>(),
                [typeof(MatchStartCountdown)] = new TypeRedirectingFormatter<MatchStartCountdown, MultiplayerCountdown>(),
                [typeof(ForceGameplayStartCountdown)] = new TypeRedirectingFormatter<ForceGameplayStartCountdown, MultiplayerCountdown>(),
                [typeof(ServerShuttingDownCountdown)] = new TypeRedirectingFormatter<ServerShuttingDownCountdown, MultiplayerCountdown>(),
                [typeof(UserActivity.ChoosingBeatmap)] = new TypeRedirectingFormatter<UserActivity.ChoosingBeatmap, UserActivity>(),
                [typeof(UserActivity.InSoloGame)] = new TypeRedirectingFormatter<UserActivity.InSoloGame, UserActivity>(),
                [typeof(UserActivity.WatchingReplay)] = new TypeRedirectingFormatter<UserActivity.WatchingReplay, UserActivity>(),
                [typeof(UserActivity.SpectatingUser)] = new TypeRedirectingFormatter<UserActivity.SpectatingUser, UserActivity>(),
                [typeof(UserActivity.SearchingForLobby)] = new TypeRedirectingFormatter<UserActivity.SearchingForLobby, UserActivity>(),
                [typeof(UserActivity.InLobby)] = new TypeRedirectingFormatter<UserActivity.InLobby, UserActivity>(),
                [typeof(UserActivity.InMultiplayerGame)] = new TypeRedirectingFormatter<UserActivity.InMultiplayerGame, UserActivity>(),
                [typeof(UserActivity.SpectatingMultiplayerGame)] = new TypeRedirectingFormatter<UserActivity.SpectatingMultiplayerGame, UserActivity>(),
                [typeof(UserActivity.InPlaylistGame)] = new TypeRedirectingFormatter<UserActivity.InPlaylistGame, UserActivity>(),
                [typeof(UserActivity.EditingBeatmap)] = new TypeRedirectingFormatter<UserActivity.EditingBeatmap, UserActivity>(),
                [typeof(UserActivity.ModdingBeatmap)] = new TypeRedirectingFormatter<UserActivity.ModdingBeatmap, UserActivity>(),
                [typeof(UserActivity.TestingBeatmap)] = new TypeRedirectingFormatter<UserActivity.TestingBeatmap, UserActivity>(),
                [typeof(UserActivity.InDailyChallengeLobby)] = new TypeRedirectingFormatter<UserActivity.InDailyChallengeLobby, UserActivity>(),
                [typeof(UserActivity.PlayingDailyChallenge)] = new TypeRedirectingFormatter<UserActivity.PlayingDailyChallenge, UserActivity>(),
                [typeof(MatchmakingQueueStatus.Searching)] = new TypeRedirectingFormatter<MatchmakingQueueStatus.Searching, MatchmakingQueueStatus>(),
                [typeof(MatchmakingQueueStatus.MatchFound)] = new TypeRedirectingFormatter<MatchmakingQueueStatus.MatchFound, MatchmakingQueueStatus>(),
                [typeof(MatchmakingQueueStatus.JoiningMatch)] = new TypeRedirectingFormatter<MatchmakingQueueStatus.JoiningMatch, MatchmakingQueueStatus>(),
                [typeof(MatchmakingRoomState)] = new TypeRedirectingFormatter<MatchmakingRoomState, MatchRoomState>(),
                [typeof(MatchmakingStageCountdown)] = new TypeRedirectingFormatter<MatchmakingStageCountdown, MultiplayerCountdown>(),
                [typeof(MatchmakingAvatarActionRequest)] = new TypeRedirectingFormatter<MatchmakingAvatarActionRequest, MatchUserRequest>(),
                [typeof(MatchmakingAvatarActionEvent)] = new TypeRedirectingFormatter<MatchmakingAvatarActionEvent, MatchServerEvent>(),
                [typeof(RankedPlayRoomState)] = new TypeRedirectingFormatter<RankedPlayRoomState, MatchRoomState>(),
                [typeof(RankedPlayStageCountdown)] = new TypeRedirectingFormatter<RankedPlayStageCountdown, MultiplayerCountdown>(),
                [typeof(TournamentCountdown)] = new TypeRedirectingFormatter<TournamentCountdown, MultiplayerCountdown>(),
                [typeof(RankedPlayCardHandReplayRequest)] = new TypeRedirectingFormatter<RankedPlayCardHandReplayRequest, MatchUserRequest>(),
                [typeof(RankedPlayCardHandReplayEvent)] = new TypeRedirectingFormatter<RankedPlayCardHandReplayEvent, MatchServerEvent>(),
                [typeof(MatchUserRequest)] = new TypeRedirectingFormatter<MatchUserRequest, MatchUserRequest>(),
                [typeof(MatchServerEvent)] = new TypeRedirectingFormatter<MatchServerEvent, MatchServerEvent>(),
                [typeof(MatchRoomState)] = new TypeRedirectingFormatter<MatchRoomState, MatchRoomState>(),
                [typeof(MatchUserState)] = new TypeRedirectingFormatter<MatchUserState, MatchUserState>(),
                [typeof(MultiplayerCountdown)] = new TypeRedirectingFormatter<MultiplayerCountdown, MultiplayerCountdown>(),
                [typeof(UserActivity)] = new TypeRedirectingFormatter<UserActivity, UserActivity>(),
                [typeof(MatchmakingQueueStatus)] = new TypeRedirectingFormatter<MatchmakingQueueStatus, MatchmakingQueueStatus>(),
            };
#else
            IEnumerable<(Type derivedType, Type baseType)> baseMap = SignalRWorkaroundTypes.BASE_TYPE_MAPPING;

            // This should not be required. The fallback should work. But something is weird with the way caching is done.
            // For future adventurers, I would not advise looking into this further. It's likely not worth the effort.
            baseMap = baseMap.Concat(baseMap.Select(t => (t.baseType, t.baseType)).Distinct());

            return new Dictionary<Type, IMessagePackFormatter>(baseMap.Select(t =>
            {
                var formatter = (IMessagePackFormatter)Activator.CreateInstance(typeof(TypeRedirectingFormatter<,>).MakeGenericType(t.derivedType, t.baseType));
                return new KeyValuePair<Type, IMessagePackFormatter>(t.derivedType, formatter);
            }));
#endif
        }

        public IMessagePackFormatter<T> GetFormatter<T>()
        {
            if (formatter_map.TryGetValue(typeof(T), out var formatter))
                return (IMessagePackFormatter<T>)formatter;

            return StandardResolver.Instance.GetFormatter<T>();
        }

        public class TypeRedirectingFormatter<TActual, TBase> : IMessagePackFormatter<TActual>
        {
            private readonly IMessagePackFormatter<TBase> baseFormatter;

            public TypeRedirectingFormatter()
            {
                baseFormatter = StandardResolver.Instance.GetFormatter<TBase>();
            }

            public void Serialize(ref MessagePackWriter writer, TActual value, MessagePackSerializerOptions options) =>
#if XBOX
                baseFormatter.Serialize(ref writer, (TBase)(object)value, options);
#else
                baseFormatter.Serialize(ref writer, (TBase)(object)value, StandardResolver.Options);
#endif

            public TActual Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options) =>
#if XBOX
                (TActual)(object)baseFormatter.Deserialize(ref reader, options);
#else
                (TActual)(object)baseFormatter.Deserialize(ref reader, StandardResolver.Options);
#endif
        }
    }
}
