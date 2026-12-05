using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityAddDynamicInteractNotify)]
public sealed class EntityAddDynamicInteractNotify : IMessage<EntityAddDynamicInteractNotify>, IMessage, IEquatable<EntityAddDynamicInteractNotify>, IDeepCloneable<EntityAddDynamicInteractNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 3;

	private long entityId_;

	public const int OptionGuidFieldNumber = 14;

	private string optionGuid_ = "";

	public const int GameCtxFieldNumber = 1;

	private GameCtxPb gameCtx_;

	public const int TextFieldNumber = 6;

	private string text_ = "";

	public const int DelayRemoveFieldNumber = 5;

	private bool delayRemove_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OptionGuid
	{
		get
		{
			return optionGuid_;
		}
		set
		{
			optionGuid_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Text
	{
		get
		{
			return text_;
		}
		set
		{
			text_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DelayRemove
	{
		get
		{
			return delayRemove_;
		}
		set
		{
			delayRemove_ = value;
		}
	}

	public static EntityAddDynamicInteractNotify Create()
	{
		return new EntityAddDynamicInteractNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAddDynamicInteractNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAddDynamicInteractNotify(EntityAddDynamicInteractNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		optionGuid_ = other.optionGuid_;
		gameCtx_ = ((other.gameCtx_ != null) ? other.gameCtx_.Clone() : null);
		text_ = other.text_;
		delayRemove_ = other.delayRemove_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAddDynamicInteractNotify Clone()
	{
		return new EntityAddDynamicInteractNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityAddDynamicInteractNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityAddDynamicInteractNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (OptionGuid != other.OptionGuid)
		{
			return false;
		}
		if (!object.Equals(GameCtx, other.GameCtx))
		{
			return false;
		}
		if (Text != other.Text)
		{
			return false;
		}
		if (DelayRemove != other.DelayRemove)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (OptionGuid.Length != 0)
		{
			num ^= OptionGuid.GetHashCode();
		}
		if (gameCtx_ != null)
		{
			num ^= GameCtx.GetHashCode();
		}
		if (Text.Length != 0)
		{
			num ^= Text.GetHashCode();
		}
		if (DelayRemove)
		{
			num ^= DelayRemove.GetHashCode();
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
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)GameCtx);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EntityId);
		}
		if (DelayRemove)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(DelayRemove);
		}
		if (Text.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(Text);
		}
		if (OptionGuid.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(OptionGuid);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (OptionGuid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OptionGuid);
		}
		if (gameCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GameCtx);
		}
		if (Text.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Text);
		}
		if (DelayRemove)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityAddDynamicInteractNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.OptionGuid.Length != 0)
		{
			OptionGuid = other.OptionGuid;
		}
		if (other.gameCtx_ != null)
		{
			if (gameCtx_ == null)
			{
				GameCtx = new GameCtxPb();
			}
			GameCtx.MergeFrom(other.GameCtx);
		}
		if (other.Text.Length != 0)
		{
			Text = other.Text;
		}
		if (other.DelayRemove)
		{
			DelayRemove = other.DelayRemove;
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
				if (gameCtx_ == null)
				{
					GameCtx = new GameCtxPb();
				}
				input.ReadMessage((IMessage)(object)GameCtx);
				break;
			case 24u:
				EntityId = input.ReadInt64();
				break;
			case 40u:
				DelayRemove = input.ReadBool();
				break;
			case 50u:
				Text = input.ReadString();
				break;
			case 114u:
				OptionGuid = input.ReadString();
				break;
			}
		}
	}
}
