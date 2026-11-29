using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public static class OptionsExtensions
{
	public static readonly Extension<MessageOptions, bool> IsMsg = new Extension<MessageOptions, bool>(1001, FieldCodec.ForBool(8008u, false));

	public static readonly Extension<MessageOptions, int> MsgID = new Extension<MessageOptions, int>(1002, FieldCodec.ForInt32(8016u, 0));

	public static readonly Extension<MessageOptions, int> ULDLMask = new Extension<MessageOptions, int>(1003, FieldCodec.ForInt32(8024u, 0));

	public static readonly Extension<MessageOptions, MSG_ROUTE_ENUM> MessageRoute = new Extension<MessageOptions, MSG_ROUTE_ENUM>(1004, FieldCodec.ForEnum<MSG_ROUTE_ENUM>(8032u, (Func<MSG_ROUTE_ENUM, int>)((MSG_ROUTE_ENUM x) => (int)x), (Func<int, MSG_ROUTE_ENUM>)((int x) => (MSG_ROUTE_ENUM)x), MSG_ROUTE_ENUM.RouteNone));

	public static readonly Extension<MessageOptions, int> Cooldown = new Extension<MessageOptions, int>(1005, FieldCodec.ForInt32(8040u, 0));

	public static readonly Extension<MessageOptions, int> NotCache = new Extension<MessageOptions, int>(1006, FieldCodec.ForInt32(8048u, 0));

	public static readonly Extension<MessageOptions, int> NetworkMask = new Extension<MessageOptions, int>(1007, FieldCodec.ForInt32(8056u, 0));

	public static readonly Extension<MessageOptions, int> MsgLock = new Extension<MessageOptions, int>(1008, FieldCodec.ForInt32(8064u, 0));

	public static readonly Extension<MessageOptions, int> NoEncrypt = new Extension<MessageOptions, int>(1009, FieldCodec.ForInt32(8072u, 0));

	public static readonly Extension<MessageOptions, int> NoReentry = new Extension<MessageOptions, int>(1010, FieldCodec.ForInt32(8080u, 0));

	public static readonly Extension<MessageOptions, int> UdpTransport = new Extension<MessageOptions, int>(1011, FieldCodec.ForInt32(8088u, 0));

	public static readonly Extension<MessageOptions, EMsgFunction> MsgFunction = new Extension<MessageOptions, EMsgFunction>(1012, FieldCodec.ForEnum<EMsgFunction>(8096u, (Func<EMsgFunction, int>)((EMsgFunction x) => (int)x), (Func<int, EMsgFunction>)((int x) => (EMsgFunction)x), EMsgFunction.FunctionNone));

	public static readonly Extension<MessageOptions, int> NeedShuffle = new Extension<MessageOptions, int>(1013, FieldCodec.ForInt32(8104u, 0));

	public static readonly Extension<MessageOptions, int> IsCompress = new Extension<MessageOptions, int>(1014, FieldCodec.ForInt32(8112u, 0));
}
