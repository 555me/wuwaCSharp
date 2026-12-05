using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActionOperationScreenNotify)]
public sealed class ActionOperationScreenNotify : IMessage<ActionOperationScreenNotify>, IMessage, IEquatable<ActionOperationScreenNotify>, IDeepCloneable<ActionOperationScreenNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 13;

	private int playerId_;

	public const int IncIdFieldNumber = 4;

	private int incId_;

	public const int TypeFieldNumber = 6;

	private ActionScreenOperationType type_;

	public const int ParamsFieldNumber = 12;

	private string params_ = "";

	public const int GameCtxFieldNumber = 3;

	private GameCtxPb gameCtx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionScreenOperationType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Params
	{
		get
		{
			return params_;
		}
		set
		{
			params_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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

	public static ActionOperationScreenNotify Create()
	{
		return new ActionOperationScreenNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionOperationScreenNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionOperationScreenNotify(ActionOperationScreenNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		incId_ = other.incId_;
		type_ = other.type_;
		params_ = other.params_;
		gameCtx_ = ((other.gameCtx_ != null) ? other.gameCtx_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionOperationScreenNotify Clone()
	{
		return new ActionOperationScreenNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActionOperationScreenNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActionOperationScreenNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Params != other.Params)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (Type != ActionScreenOperationType.Close)
		{
			num ^= Type.GetHashCode();
		}
		if (Params.Length != 0)
		{
			num ^= Params.GetHashCode();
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
		if (gameCtx_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)GameCtx);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(IncId);
		}
		if (Type != ActionScreenOperationType.Close)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)Type);
		}
		if (Params.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(Params);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PlayerId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (Type != ActionScreenOperationType.Close)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Params.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Params);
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
	public void MergeFrom(ActionOperationScreenNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.Type != ActionScreenOperationType.Close)
		{
			Type = other.Type;
		}
		if (other.Params.Length != 0)
		{
			Params = other.Params;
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
			case 26u:
				if (gameCtx_ == null)
				{
					GameCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)GameCtx);
				break;
			case 32u:
				IncId = input.ReadInt32();
				break;
			case 48u:
				Type = (ActionScreenOperationType)input.ReadEnum();
				break;
			case 98u:
				Params = input.ReadString();
				break;
			case 104u:
				PlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
