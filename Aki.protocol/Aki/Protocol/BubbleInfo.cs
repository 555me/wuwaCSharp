using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BubbleInfo : IMessage<BubbleInfo>, IMessage, IEquatable<BubbleInfo>, IDeepCloneable<BubbleInfo>, IBufferMessage
{
	private static readonly MessageParser<BubbleInfo> _parser = new MessageParser<BubbleInfo>((Func<BubbleInfo>)(() => new BubbleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ActionGuidFieldNumber = 1;

	private string actionGuid_ = "";

	public const int GameCtxFieldNumber = 2;

	private GameCtxPb gameCtx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BubbleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ActionGuid
	{
		get
		{
			return actionGuid_;
		}
		set
		{
			actionGuid_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCtxPb GameCtx
	{
		get
		{
			return gameCtx_;
		}
		set
		{
			gameCtx_ = value;
		}
	}

	public static BubbleInfo Create()
	{
		return new BubbleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BubbleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BubbleInfo(BubbleInfo other)
		: this()
	{
		actionGuid_ = other.actionGuid_;
		gameCtx_ = ((other.gameCtx_ != null) ? other.gameCtx_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BubbleInfo Clone()
	{
		return new BubbleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BubbleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BubbleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActionGuid != other.ActionGuid)
		{
			return false;
		}
		if (!object.Equals(GameCtx, other.GameCtx))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActionGuid.Length != 0)
		{
			num ^= ActionGuid.GetHashCode();
		}
		if (gameCtx_ != null)
		{
			num ^= GameCtx.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (ActionGuid.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(ActionGuid);
		}
		if (gameCtx_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GameCtx);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ActionGuid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ActionGuid);
		}
		if (gameCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BubbleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActionGuid.Length != 0)
		{
			ActionGuid = other.ActionGuid;
		}
		if (other.gameCtx_ != null)
		{
			if (gameCtx_ == null)
			{
				GameCtx = new GameCtxPb();
			}
			GameCtx.MergeFrom(other.GameCtx);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				ActionGuid = input.ReadString();
				break;
			case 18u:
				if (gameCtx_ == null)
				{
					GameCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)GameCtx);
				break;
			}
		}
	}
}
