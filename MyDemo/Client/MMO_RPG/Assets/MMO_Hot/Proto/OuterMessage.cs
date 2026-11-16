using LightProto;
using System;
using MemoryPack;
using System.Collections.Generic;
using Fantasy;
using Fantasy.Pool;
using Fantasy.Network.Interface;
using Fantasy.Serialize;

#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS8618
// ReSharper disable InconsistentNaming
// ReSharper disable CollectionNeverUpdated.Global
// ReSharper disable RedundantTypeArgumentsOfMethod
// ReSharper disable PartialTypeWithSinglePart
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable PreferConcreteValueOverDefault
// ReSharper disable RedundantNameQualifier
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable CheckNamespace
// ReSharper disable FieldCanBeMadeReadOnly.Global
// ReSharper disable RedundantUsingDirective
// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
namespace Fantasy
{
    /// <summary>
    /// 由 Game 确认的一次动作；用开始时间恢复进度，用 Version 防止重复播放特效
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class PlayerActionSnapshot : AMessage, IDisposable
    {
        public static PlayerActionSnapshot Create(bool autoReturn = true)
        {
            var playerActionSnapshot = MessageObjectPool<PlayerActionSnapshot>.Rent();
            playerActionSnapshot.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                playerActionSnapshot.SetIsPool(false);
            }

            return playerActionSnapshot;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            Kind = default;
            Version = default;
            Sequence = default;
            StartedAtServerTimeMs = default;
            DurationMs = default;
            RotationY = default;
            OriginX = default;
            OriginY = default;
            OriginZ = default;
            MessageObjectPool<PlayerActionSnapshot>.Return(this);
        }
        [ProtoMember(1)]
        public PlayerActionKind Kind { get; set; }
        [ProtoMember(2)]
        public uint Version { get; set; }
        [ProtoMember(3)]
        public uint Sequence { get; set; }
        [ProtoMember(4)]
        public long StartedAtServerTimeMs { get; set; }
        [ProtoMember(5)]
        public int DurationMs { get; set; }
        [ProtoMember(6)]
        public float RotationY { get; set; }
        [ProtoMember(7)]
        public float OriginX { get; set; }
        [ProtoMember(8)]
        public float OriginY { get; set; }
        [ProtoMember(9)]
        public float OriginZ { get; set; }
    }
    /// <summary>
    /// 位置为世界坐标；RotationY 为角度，Speed 为实际水平速度（米/秒）
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class MovementSnapshot : AMessage, IDisposable
    {
        public static MovementSnapshot Create(bool autoReturn = true)
        {
            var movementSnapshot = MessageObjectPool<MovementSnapshot>.Rent();
            movementSnapshot.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                movementSnapshot.SetIsPool(false);
            }

            return movementSnapshot;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            X = default;
            Y = default;
            Z = default;
            RotationY = default;
            State = default;
            Speed = default;
            MessageObjectPool<MovementSnapshot>.Return(this);
        }
        [ProtoMember(1)]
        public float X { get; set; }
        [ProtoMember(2)]
        public float Y { get; set; }
        [ProtoMember(3)]
        public float Z { get; set; }
        [ProtoMember(4)]
        public float RotationY { get; set; }
        [ProtoMember(5)]
        public PlayerMotionState State { get; set; }
        [ProtoMember(6)]
        public float Speed { get; set; }
    }
    /// <summary>
    /// 只发给角色本人的数据，不包含登录账号
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class PlayerInfo : AMessage, IDisposable
    {
        public static PlayerInfo Create(bool autoReturn = true)
        {
            var playerInfo = MessageObjectPool<PlayerInfo>.Rent();
            playerInfo.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                playerInfo.SetIsPool(false);
            }

            return playerInfo;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            RoleId = default;
            NickName = default;
            Hp = default;
            MaxHp = default;
            Mp = default;
            MaxMp = default;
            Gold = default;
            if (Movement != null)
            {
                Movement.Dispose();
                Movement = null;
            }
            MessageObjectPool<PlayerInfo>.Return(this);
        }
        [ProtoMember(1)]
        public long RoleId { get; set; }
        [ProtoMember(2)]
        public string NickName { get; set; }
        [ProtoMember(3)]
        public long Hp { get; set; }
        [ProtoMember(4)]
        public long MaxHp { get; set; }
        [ProtoMember(5)]
        public long Mp { get; set; }
        [ProtoMember(6)]
        public long MaxMp { get; set; }
        [ProtoMember(7)]
        public long Gold { get; set; }
        [ProtoMember(8)]
        public MovementSnapshot Movement { get; set; }
    }
    /// <summary>
    /// 其他玩家可见的初始数据；Version 为移动版本，SpawnRevision 为当前 Game 世界内的上线顺序
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class PlayerPresence : AMessage, IDisposable
    {
        public static PlayerPresence Create(bool autoReturn = true)
        {
            var playerPresence = MessageObjectPool<PlayerPresence>.Rent();
            playerPresence.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                playerPresence.SetIsPool(false);
            }

            return playerPresence;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            RoleId = default;
            NickName = default;
            if (Movement != null)
            {
                Movement.Dispose();
                Movement = null;
            }
            Version = default;
            SpawnId = default;
            ServerTimeMs = default;
            SpawnRevision = default;
            if (Action != null)
            {
                Action.Dispose();
                Action = null;
            }
            MessageObjectPool<PlayerPresence>.Return(this);
        }
        [ProtoMember(1)]
        public long RoleId { get; set; }
        [ProtoMember(2)]
        public string NickName { get; set; }
        [ProtoMember(3)]
        public MovementSnapshot Movement { get; set; }
        [ProtoMember(4)]
        public uint Version { get; set; }
        [ProtoMember(5)]
        public long SpawnId { get; set; }
        [ProtoMember(6)]
        public long ServerTimeMs { get; set; }
        [ProtoMember(7)]
        public ulong SpawnRevision { get; set; }
        [ProtoMember(8)]
        public PlayerActionSnapshot Action { get; set; }
    }
    /// <summary>
    /// 注册账号
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2A_RegisterRequest : AMessage, IRequest
    {
        public static C2A_RegisterRequest Create(bool autoReturn = true)
        {
            var c2A_RegisterRequest = MessageObjectPool<C2A_RegisterRequest>.Rent();
            c2A_RegisterRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2A_RegisterRequest.SetIsPool(false);
            }

            return c2A_RegisterRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            AccountUser = default;
            Password = default;
            MessageObjectPool<C2A_RegisterRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2A_RegisterRequest; }
        [ProtoIgnore]
        public A2C_RegisterResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string AccountUser { get; set; }
        [ProtoMember(2)]
        public string Password { get; set; }
    }
    /// <summary>
    /// 注册结果
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class A2C_RegisterResponse : AMessage, IResponse
    {
        public static A2C_RegisterResponse Create(bool autoReturn = true)
        {
            var a2C_RegisterResponse = MessageObjectPool<A2C_RegisterResponse>.Rent();
            a2C_RegisterResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                a2C_RegisterResponse.SetIsPool(false);
            }

            return a2C_RegisterResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            MessageObjectPool<A2C_RegisterResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.A2C_RegisterResponse; }
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
    }
    /// <summary>
    /// 鉴权登录
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2A_LoginRequest : AMessage, IRequest
    {
        public static C2A_LoginRequest Create(bool autoReturn = true)
        {
            var c2A_LoginRequest = MessageObjectPool<C2A_LoginRequest>.Rent();
            c2A_LoginRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2A_LoginRequest.SetIsPool(false);
            }

            return c2A_LoginRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            AccountUser = default;
            Password = default;
            MessageObjectPool<C2A_LoginRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2A_LoginRequest; }
        [ProtoIgnore]
        public A2C_LoginResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string AccountUser { get; set; }
        [ProtoMember(2)]
        public string Password { get; set; }
    }
    /// <summary>
    /// 凭证和 Gate 地址分别返回，客户端不用解析 Token
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class A2C_LoginResponse : AMessage, IResponse
    {
        public static A2C_LoginResponse Create(bool autoReturn = true)
        {
            var a2C_LoginResponse = MessageObjectPool<A2C_LoginResponse>.Rent();
            a2C_LoginResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                a2C_LoginResponse.SetIsPool(false);
            }

            return a2C_LoginResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Token = default;
            Result = default;
            GateAddress = default;
            MessageObjectPool<A2C_LoginResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.A2C_LoginResponse; }
        [ProtoMember(4)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public string Token { get; set; }
        [ProtoMember(2)]
        public ResultCode Result { get; set; }
        [ProtoMember(3)]
        public string GateAddress { get; set; }
    }
    /// <summary>
    /// 账号身份和目标 Gate 均从签名 Token 获取
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_LoginRequest : AMessage, IRequest
    {
        public static C2G_LoginRequest Create(bool autoReturn = true)
        {
            var c2G_LoginRequest = MessageObjectPool<C2G_LoginRequest>.Rent();
            c2G_LoginRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2G_LoginRequest.SetIsPool(false);
            }

            return c2G_LoginRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            Token = default;
            ProtocolVersion = default;
            MessageObjectPool<C2G_LoginRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_LoginRequest; }
        [ProtoIgnore]
        public G2C_LoginResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string Token { get; set; }
        [ProtoMember(2)]
        public uint ProtocolVersion { get; set; }
    }
    /// <summary>
    /// Gate 登录结果
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_LoginResponse : AMessage, IResponse
    {
        public static G2C_LoginResponse Create(bool autoReturn = true)
        {
            var g2C_LoginResponse = MessageObjectPool<G2C_LoginResponse>.Rent();
            g2C_LoginResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_LoginResponse.SetIsPool(false);
            }

            return g2C_LoginResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            MessageObjectPool<G2C_LoginResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_LoginResponse; }
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
    }
    /// <summary>
    /// 账号在另一条连接登录
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_RepeatLogin : AMessage, IMessage
    {
        public static G2C_RepeatLogin Create(bool autoReturn = true)
        {
            var g2C_RepeatLogin = MessageObjectPool<G2C_RepeatLogin>.Rent();
            g2C_RepeatLogin.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_RepeatLogin.SetIsPool(false);
            }

            return g2C_RepeatLogin;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            MessageObjectPool<G2C_RepeatLogin>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_RepeatLogin; }
    }
    /// <summary>
    /// 预备进入公共世界；场景完成后还需 WorldReady，不立即发布上线
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_EnterGameRequest : AMessage, IRequest
    {
        public static C2G_EnterGameRequest Create(bool autoReturn = true)
        {
            var c2G_EnterGameRequest = MessageObjectPool<C2G_EnterGameRequest>.Rent();
            c2G_EnterGameRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2G_EnterGameRequest.SetIsPool(false);
            }

            return c2G_EnterGameRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            MessageObjectPool<C2G_EnterGameRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_EnterGameRequest; }
        [ProtoIgnore]
        public G2C_EnterGameResponse ResponseType { get; set; }
    }
    /// <summary>
    /// Success 时必须携带 Info；RoleNotFound 时进入创建角色界面
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_EnterGameResponse : AMessage, IResponse
    {
        public static G2C_EnterGameResponse Create(bool autoReturn = true)
        {
            var g2C_EnterGameResponse = MessageObjectPool<G2C_EnterGameResponse>.Rent();
            g2C_EnterGameResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_EnterGameResponse.SetIsPool(false);
            }

            return g2C_EnterGameResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            if (Info != null)
            {
                Info.Dispose();
                Info = null;
            }
            WorldSessionId = default;
            WorldId = default;
            MessageObjectPool<G2C_EnterGameResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_EnterGameResponse; }
        [ProtoMember(5)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
        [ProtoMember(2)]
        public PlayerInfo Info { get; set; }
        [ProtoMember(3)]
        public long WorldSessionId { get; set; }
        [ProtoMember(4)]
        public int WorldId { get; set; }
    }
    /// <summary>
    /// 场景加载、角色放置完成后提交；进入与就绪分开，未就绪角色不参与同步
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_WorldReadyRequest : AMessage, IRequest
    {
        public static C2G_WorldReadyRequest Create(bool autoReturn = true)
        {
            var c2G_WorldReadyRequest = MessageObjectPool<C2G_WorldReadyRequest>.Rent();
            c2G_WorldReadyRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2G_WorldReadyRequest.SetIsPool(false);
            }

            return c2G_WorldReadyRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            WorldSessionId = default;
            MessageObjectPool<C2G_WorldReadyRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_WorldReadyRequest; }
        [ProtoIgnore]
        public G2C_WorldReadyResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public long WorldSessionId { get; set; }
    }
    /// <summary>
    /// 就绪成功返回当前可见角色的完整基线
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_WorldReadyResponse : AMessage, IResponse
    {
        public static G2C_WorldReadyResponse Create(bool autoReturn = true)
        {
            var g2C_WorldReadyResponse = MessageObjectPool<G2C_WorldReadyResponse>.Rent();
            g2C_WorldReadyResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_WorldReadyResponse.SetIsPool(false);
            }

            return g2C_WorldReadyResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            foreach (var __t in Players) __t.Dispose();
            Players.Clear();
            MessageObjectPool<G2C_WorldReadyResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_WorldReadyResponse; }
        [ProtoMember(3)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
        [ProtoMember(2)]
        public List<PlayerPresence> Players { get; set; } = new List<PlayerPresence>();
    }
    /// <summary>
    /// 创建当前账号的唯一角色
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_CreateRoleRequest : AMessage, IRequest
    {
        public static C2G_CreateRoleRequest Create(bool autoReturn = true)
        {
            var c2G_CreateRoleRequest = MessageObjectPool<C2G_CreateRoleRequest>.Rent();
            c2G_CreateRoleRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2G_CreateRoleRequest.SetIsPool(false);
            }

            return c2G_CreateRoleRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            NickName = default;
            MessageObjectPool<C2G_CreateRoleRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_CreateRoleRequest; }
        [ProtoIgnore]
        public G2C_CreateRoleResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string NickName { get; set; }
    }
    /// <summary>
    /// 只返回创建结果，角色初始数据统一由 EnterGame 获取
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_CreateRoleResponse : AMessage, IResponse
    {
        public static G2C_CreateRoleResponse Create(bool autoReturn = true)
        {
            var g2C_CreateRoleResponse = MessageObjectPool<G2C_CreateRoleResponse>.Rent();
            g2C_CreateRoleResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_CreateRoleResponse.SetIsPool(false);
            }

            return g2C_CreateRoleResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            MessageObjectPool<G2C_CreateRoleResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_CreateRoleResponse; }
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
    }
    /// <summary>
    /// 客户端移动采样；Gate 通过 PlayerRouteType 自动转发到当前 OnlineInfo 实体
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_PlayerMove : AMessage, ICustomRouteMessage
    {
        public static C2G_PlayerMove Create(bool autoReturn = true)
        {
            var c2G_PlayerMove = MessageObjectPool<C2G_PlayerMove>.Rent();
            c2G_PlayerMove.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2G_PlayerMove.SetIsPool(false);
            }

            return c2G_PlayerMove;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            Sequence = default;
            if (Movement != null)
            {
                Movement.Dispose();
                Movement = null;
            }
            WorldSessionId = default;
            MovementEpoch = default;
            MessageObjectPool<C2G_PlayerMove>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_PlayerMove; }
        [ProtoIgnore]
        public int RouteType => Fantasy.RouteType.PlayerRouteType;
        [ProtoMember(1)]
        public uint Sequence { get; set; }
        [ProtoMember(2)]
        public MovementSnapshot Movement { get; set; }
        [ProtoMember(3)]
        public long WorldSessionId { get; set; }
        [ProtoMember(4)]
        public uint MovementEpoch { get; set; }
    }
    /// <summary>
    /// 只用于其他玩家的移动；Version 由 Game 递增生成
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_PlayerMove : AMessage, IMessage
    {
        public static G2C_PlayerMove Create(bool autoReturn = true)
        {
            var g2C_PlayerMove = MessageObjectPool<G2C_PlayerMove>.Rent();
            g2C_PlayerMove.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_PlayerMove.SetIsPool(false);
            }

            return g2C_PlayerMove;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            RoleId = default;
            Version = default;
            if (Movement != null)
            {
                Movement.Dispose();
                Movement = null;
            }
            WorldSessionId = default;
            SpawnId = default;
            ServerTimeMs = default;
            SpawnRevision = default;
            MessageObjectPool<G2C_PlayerMove>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_PlayerMove; }
        [ProtoMember(1)]
        public long RoleId { get; set; }
        [ProtoMember(2)]
        public uint Version { get; set; }
        [ProtoMember(3)]
        public MovementSnapshot Movement { get; set; }
        [ProtoMember(4)]
        public long WorldSessionId { get; set; }
        [ProtoMember(5)]
        public long SpawnId { get; set; }
        [ProtoMember(6)]
        public long ServerTimeMs { get; set; }
        [ProtoMember(7)]
        public ulong SpawnRevision { get; set; }
    }
    /// <summary>
    /// 只发给本人；AckSequence 是触发回正的序号；重复发送同一代次以恢复丢失的回正
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_PlayerPositionCorrection : AMessage, IMessage
    {
        public static G2C_PlayerPositionCorrection Create(bool autoReturn = true)
        {
            var g2C_PlayerPositionCorrection = MessageObjectPool<G2C_PlayerPositionCorrection>.Rent();
            g2C_PlayerPositionCorrection.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_PlayerPositionCorrection.SetIsPool(false);
            }

            return g2C_PlayerPositionCorrection;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            AckSequence = default;
            if (Movement != null)
            {
                Movement.Dispose();
                Movement = null;
            }
            WorldSessionId = default;
            MovementEpoch = default;
            MessageObjectPool<G2C_PlayerPositionCorrection>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_PlayerPositionCorrection; }
        [ProtoMember(1)]
        public uint AckSequence { get; set; }
        [ProtoMember(2)]
        public MovementSnapshot Movement { get; set; }
        [ProtoMember(3)]
        public long WorldSessionId { get; set; }
        [ProtoMember(4)]
        public uint MovementEpoch { get; set; }
    }
    /// <summary>
    /// 创建或更新远端角色外观
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_PlayerEntered : AMessage, IMessage
    {
        public static G2C_PlayerEntered Create(bool autoReturn = true)
        {
            var g2C_PlayerEntered = MessageObjectPool<G2C_PlayerEntered>.Rent();
            g2C_PlayerEntered.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_PlayerEntered.SetIsPool(false);
            }

            return g2C_PlayerEntered;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            if (Player != null)
            {
                Player.Dispose();
                Player = null;
            }
            WorldSessionId = default;
            MessageObjectPool<G2C_PlayerEntered>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_PlayerEntered; }
        [ProtoMember(1)]
        public PlayerPresence Player { get; set; }
        [ProtoMember(2)]
        public long WorldSessionId { get; set; }
    }
    /// <summary>
    /// 删除远端角色
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_PlayerLeft : AMessage, IMessage
    {
        public static G2C_PlayerLeft Create(bool autoReturn = true)
        {
            var g2C_PlayerLeft = MessageObjectPool<G2C_PlayerLeft>.Rent();
            g2C_PlayerLeft.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_PlayerLeft.SetIsPool(false);
            }

            return g2C_PlayerLeft;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            RoleId = default;
            WorldSessionId = default;
            SpawnId = default;
            SpawnRevision = default;
            MessageObjectPool<G2C_PlayerLeft>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_PlayerLeft; }
        [ProtoMember(1)]
        public long RoleId { get; set; }
        [ProtoMember(2)]
        public long WorldSessionId { get; set; }
        [ProtoMember(3)]
        public long SpawnId { get; set; }
        [ProtoMember(4)]
        public ulong SpawnRevision { get; set; }
    }
    /// <summary>
    /// 动作命令单独发送，不与高频移动快照合并；Gate 通过 PlayerRouteType 自动转发到当前 OnlineInfo 实体
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_PlayerActionRequest : AMessage, ICustomRouteRequest
    {
        public static C2G_PlayerActionRequest Create(bool autoReturn = true)
        {
            var c2G_PlayerActionRequest = MessageObjectPool<C2G_PlayerActionRequest>.Rent();
            c2G_PlayerActionRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2G_PlayerActionRequest.SetIsPool(false);
            }

            return c2G_PlayerActionRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            Sequence = default;
            Kind = default;
            RotationY = default;
            WorldSessionId = default;
            MovementEpoch = default;
            CancelSequence = default;
            MessageObjectPool<C2G_PlayerActionRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_PlayerActionRequest; }
        [ProtoIgnore]
        public G2C_PlayerActionResponse ResponseType { get; set; }
        [ProtoIgnore]
        public int RouteType => Fantasy.RouteType.PlayerRouteType;
        [ProtoMember(1)]
        public uint Sequence { get; set; }
        [ProtoMember(2)]
        public PlayerActionKind Kind { get; set; }
        [ProtoMember(3)]
        public float RotationY { get; set; }
        [ProtoMember(4)]
        public long WorldSessionId { get; set; }
        [ProtoMember(5)]
        public uint MovementEpoch { get; set; }
        [ProtoMember(6)]
        public uint CancelSequence { get; set; }
    }
    /// <summary>
    /// 请求序号原样回传，客户端只能回滚同一条仍在播放的预测，不能取消后发的新动作
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_PlayerActionResponse : AMessage, ICustomRouteResponse
    {
        public static G2C_PlayerActionResponse Create(bool autoReturn = true)
        {
            var g2C_PlayerActionResponse = MessageObjectPool<G2C_PlayerActionResponse>.Rent();
            g2C_PlayerActionResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_PlayerActionResponse.SetIsPool(false);
            }

            return g2C_PlayerActionResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            Sequence = default;
            if (Action != null)
            {
                Action.Dispose();
                Action = null;
            }
            ServerTimeMs = default;
            MessageObjectPool<G2C_PlayerActionResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_PlayerActionResponse; }
        [ProtoMember(5)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
        [ProtoMember(2)]
        public uint Sequence { get; set; }
        [ProtoMember(3)]
        public PlayerActionSnapshot Action { get; set; }
        [ProtoMember(4)]
        public long ServerTimeMs { get; set; }
    }
    /// <summary>
    /// 立刻向其他可见玩家发送的一次动作，不经过移动复制周期合并
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_PlayerAction : AMessage, IMessage
    {
        public static G2C_PlayerAction Create(bool autoReturn = true)
        {
            var g2C_PlayerAction = MessageObjectPool<G2C_PlayerAction>.Rent();
            g2C_PlayerAction.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                g2C_PlayerAction.SetIsPool(false);
            }

            return g2C_PlayerAction;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            RoleId = default;
            if (Action != null)
            {
                Action.Dispose();
                Action = null;
            }
            WorldSessionId = default;
            SpawnId = default;
            SpawnRevision = default;
            ServerTimeMs = default;
            MessageObjectPool<G2C_PlayerAction>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_PlayerAction; }
        [ProtoMember(1)]
        public long RoleId { get; set; }
        [ProtoMember(2)]
        public PlayerActionSnapshot Action { get; set; }
        [ProtoMember(3)]
        public long WorldSessionId { get; set; }
        [ProtoMember(4)]
        public long SpawnId { get; set; }
        [ProtoMember(5)]
        public ulong SpawnRevision { get; set; }
        [ProtoMember(6)]
        public long ServerTimeMs { get; set; }
    }
    /// <summary>
    /// 向当前全服频道发送纯文本；发送者身份由 Game 的路由实体确定
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2Chat_SendRequest : AMessage, ICustomRouteRequest
    {
        public static C2Chat_SendRequest Create(bool autoReturn = true)
        {
            var c2Chat_SendRequest = MessageObjectPool<C2Chat_SendRequest>.Rent();
            c2Chat_SendRequest.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2Chat_SendRequest.SetIsPool(false);
            }

            return c2Chat_SendRequest;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            Content = default;
            WorldSessionId = default;
            MessageObjectPool<C2Chat_SendRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2Chat_SendRequest; }
        [ProtoIgnore]
        public Chat2C_SendResponse ResponseType { get; set; }
        [ProtoIgnore]
        public int RouteType => Fantasy.RouteType.ChatRouteType;
        [ProtoMember(1)]
        public string Content { get; set; }
        [ProtoMember(2)]
        public long WorldSessionId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class Chat2C_SendResponse : AMessage, ICustomRouteResponse
    {
        public static Chat2C_SendResponse Create(bool autoReturn = true)
        {
            var chat2C_SendResponse = MessageObjectPool<Chat2C_SendResponse>.Rent();
            chat2C_SendResponse.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                chat2C_SendResponse.SetIsPool(false);
            }

            return chat2C_SendResponse;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            MessageObjectPool<Chat2C_SendResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.Chat2C_SendResponse; }
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
    }
    /// <summary>
    /// 全服频道消息；Game 生成发送者资料和序号
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class Chat2C_Message : AMessage, IMessage
    {
        public static Chat2C_Message Create(bool autoReturn = true)
        {
            var chat2C_Message = MessageObjectPool<Chat2C_Message>.Rent();
            chat2C_Message.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                chat2C_Message.SetIsPool(false);
            }

            return chat2C_Message;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            RoleId = default;
            NickName = default;
            Content = default;
            SentAtUnixMs = default;
            WorldSessionId = default;
            MessageObjectPool<Chat2C_Message>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.Chat2C_Message; }
        [ProtoMember(1)]
        public long RoleId { get; set; }
        [ProtoMember(2)]
        public string NickName { get; set; }
        [ProtoMember(3)]
        public string Content { get; set; }
        [ProtoMember(4)]
        public long SentAtUnixMs { get; set; }
        [ProtoMember(5)]
        public long WorldSessionId { get; set; }
    }
    /// <summary>
    /// 服务端持久化的单格物品；空格不发送
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class InventoryEntry : AMessage, IDisposable
    {
        public static InventoryEntry Create(bool autoReturn = true)
        {
            var inventoryEntry = MessageObjectPool<InventoryEntry>.Rent();
            inventoryEntry.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                inventoryEntry.SetIsPool(false);
            }

            return inventoryEntry;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            Slot = default;
            InstanceId = default;
            ItemId = default;
            Count = default;
            MessageObjectPool<InventoryEntry>.Return(this);
        }
        [ProtoMember(1)]
        public int Slot { get; set; }
        [ProtoMember(2)]
        public long InstanceId { get; set; }
        [ProtoMember(3)]
        public int ItemId { get; set; }
        [ProtoMember(4)]
        public int Count { get; set; }
    }
    /// <summary>
    /// 读取、移动或整理背包；移动时用实例ID防止旧拖拽作用于新物品
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2Inventory_Request : AMessage, ICustomRouteRequest
    {
        public static C2Inventory_Request Create(bool autoReturn = true)
        {
            var c2Inventory_Request = MessageObjectPool<C2Inventory_Request>.Rent();
            c2Inventory_Request.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2Inventory_Request.SetIsPool(false);
            }

            return c2Inventory_Request;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            WorldSessionId = default;
            Operation = default;
            FromSlot = default;
            ToSlot = default;
            ExpectedInstanceId = default;
            ExpectedVersion = default;
            MessageObjectPool<C2Inventory_Request>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2Inventory_Request; }
        [ProtoIgnore]
        public Inventory2C_Response ResponseType { get; set; }
        [ProtoIgnore]
        public int RouteType => Fantasy.RouteType.PlayerRouteType;
        [ProtoMember(1)]
        public long WorldSessionId { get; set; }
        [ProtoMember(2)]
        public int Operation { get; set; }
        [ProtoMember(3)]
        public int FromSlot { get; set; }
        [ProtoMember(4)]
        public int ToSlot { get; set; }
        [ProtoMember(5)]
        public long ExpectedInstanceId { get; set; }
        [ProtoMember(6)]
        public ulong ExpectedVersion { get; set; }
    }
    /// <summary>
    /// 当前背包完整权威快照；固定80格，操作频率低，避免客户端拼补丁状态
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class Inventory2C_Response : AMessage, ICustomRouteResponse
    {
        public static Inventory2C_Response Create(bool autoReturn = true)
        {
            var inventory2C_Response = MessageObjectPool<Inventory2C_Response>.Rent();
            inventory2C_Response.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                inventory2C_Response.SetIsPool(false);
            }

            return inventory2C_Response;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            Capacity = default;
            Version = default;
            foreach (var __t in Entries) __t.Dispose();
            Entries.Clear();
            MessageObjectPool<Inventory2C_Response>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.Inventory2C_Response; }
        [ProtoMember(5)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
        [ProtoMember(2)]
        public int Capacity { get; set; }
        [ProtoMember(3)]
        public ulong Version { get; set; }
        [ProtoMember(4)]
        public List<InventoryEntry> Entries { get; set; } = new List<InventoryEntry>();
    }
    /// <summary>
    /// 邮件附件；物品 ID 来自服务端配置表
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class MailAttachment : AMessage, IDisposable
    {
        public static MailAttachment Create(bool autoReturn = true)
        {
            var mailAttachment = MessageObjectPool<MailAttachment>.Rent();
            mailAttachment.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                mailAttachment.SetIsPool(false);
            }

            return mailAttachment;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ItemId = default;
            Count = default;
            MessageObjectPool<MailAttachment>.Return(this);
        }
        [ProtoMember(1)]
        public int ItemId { get; set; }
        [ProtoMember(2)]
        public int Count { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class MailInfo : AMessage, IDisposable
    {
        public static MailInfo Create(bool autoReturn = true)
        {
            var mailInfo = MessageObjectPool<MailInfo>.Rent();
            mailInfo.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                mailInfo.SetIsPool(false);
            }

            return mailInfo;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            MailId = default;
            Sender = default;
            Title = default;
            Content = default;
            SentAtUnixMs = default;
            ExpiresAtUnixMs = default;
            Gold = default;
            foreach (var __t in Items) __t.Dispose();
            Items.Clear();
            IsRead = default;
            Claimed = default;
            MessageObjectPool<MailInfo>.Return(this);
        }
        [ProtoMember(1)]
        public long MailId { get; set; }
        [ProtoMember(2)]
        public string Sender { get; set; }
        [ProtoMember(3)]
        public string Title { get; set; }
        [ProtoMember(4)]
        public string Content { get; set; }
        [ProtoMember(5)]
        public long SentAtUnixMs { get; set; }
        [ProtoMember(6)]
        public long ExpiresAtUnixMs { get; set; }
        [ProtoMember(7)]
        public long Gold { get; set; }
        [ProtoMember(8)]
        public List<MailAttachment> Items { get; set; } = new List<MailAttachment>();
        [ProtoMember(9)]
        public bool IsRead { get; set; }
        [ProtoMember(10)]
        public bool Claimed { get; set; }
    }
    /// <summary>
    /// 0=列表，1=阅读，2=领取全部附件，3=删除
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2Mail_Request : AMessage, ICustomRouteRequest
    {
        public static C2Mail_Request Create(bool autoReturn = true)
        {
            var c2Mail_Request = MessageObjectPool<C2Mail_Request>.Rent();
            c2Mail_Request.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                c2Mail_Request.SetIsPool(false);
            }

            return c2Mail_Request;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            WorldSessionId = default;
            Operation = default;
            MailId = default;
            MessageObjectPool<C2Mail_Request>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2Mail_Request; }
        [ProtoIgnore]
        public Mail2C_Response ResponseType { get; set; }
        [ProtoIgnore]
        public int RouteType => Fantasy.RouteType.PlayerRouteType;
        [ProtoMember(1)]
        public long WorldSessionId { get; set; }
        [ProtoMember(2)]
        public int Operation { get; set; }
        [ProtoMember(3)]
        public long MailId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class Mail2C_Response : AMessage, ICustomRouteResponse
    {
        public static Mail2C_Response Create(bool autoReturn = true)
        {
            var mail2C_Response = MessageObjectPool<Mail2C_Response>.Rent();
            mail2C_Response.AutoReturn = autoReturn;

            if (!autoReturn)
            {
                mail2C_Response.SetIsPool(false);
            }

            return mail2C_Response;
        }

        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return;
            ErrorCode = 0;
            Result = default;
            foreach (var __t in Mails) __t.Dispose();
            Mails.Clear();
            InventoryVersion = default;
            Gold = default;
            MessageObjectPool<Mail2C_Response>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.Mail2C_Response; }
        [ProtoMember(5)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public ResultCode Result { get; set; }
        [ProtoMember(2)]
        public List<MailInfo> Mails { get; set; } = new List<MailInfo>();
        [ProtoMember(3)]
        public ulong InventoryVersion { get; set; }
        [ProtoMember(4)]
        public long Gold { get; set; }
    }
}