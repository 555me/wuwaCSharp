using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityFoundationCoreChangeNotify)]
public sealed class EntityFoundationCoreChangeNotify : IMessage<EntityFoundationCoreChangeNotify>, IMessage, IEquatable<EntityFoundationCoreChangeNotify>, IDeepCloneable<EntityFoundationCoreChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FoundationEntityIdFieldNumber = 12;

	private int foundationEntityId_;

	public const int HasFoundationCoreFieldNumber = 14;

	private bool hasFoundationCore_;

	public const int FoundationCoreInfoFieldNumber = 3;

	private FoundationCoreInfo foundationCoreInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FoundationEntityId
	{
		get
		{
			return foundationEntityId_;
		}
		set
		{
			foundationEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFoundationCore
	{
		get
		{
			return hasFoundationCore_;
		}
		set
		{
			hasFoundationCore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreInfo FoundationCoreInfo
	{
		get
		{
			return foundationCoreInfo_;
		}
		set
		{
			foundationCoreInfo_ = value;
		}
	}

	public static EntityFoundationCoreChangeNotify Create()
	{
		return new EntityFoundationCoreChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFoundationCoreChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFoundationCoreChangeNotify(EntityFoundationCoreChangeNotify other)
		: this()
	{
		foundationEntityId_ = other.foundationEntityId_;
		hasFoundationCore_ = other.hasFoundationCore_;
		foundationCoreInfo_ = ((other.foundationCoreInfo_ != null) ? other.foundationCoreInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFoundationCoreChangeNotify Clone()
	{
		return new EntityFoundationCoreChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityFoundationCoreChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityFoundationCoreChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FoundationEntityId != other.FoundationEntityId)
		{
			return false;
		}
		if (HasFoundationCore != other.HasFoundationCore)
		{
			return false;
		}
		if (!object.Equals(FoundationCoreInfo, other.FoundationCoreInfo))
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
		if (FoundationEntityId != 0)
		{
			num ^= FoundationEntityId.GetHashCode();
		}
		if (HasFoundationCore)
		{
			num ^= HasFoundationCore.GetHashCode();
		}
		if (foundationCoreInfo_ != null)
		{
			num ^= FoundationCoreInfo.GetHashCode();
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
		if (foundationCoreInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)FoundationCoreInfo);
		}
		if (FoundationEntityId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(FoundationEntityId);
		}
		if (HasFoundationCore)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(HasFoundationCore);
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
		if (FoundationEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FoundationEntityId);
		}
		if (HasFoundationCore)
		{
			num += 2;
		}
		if (foundationCoreInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FoundationCoreInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityFoundationCoreChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.FoundationEntityId != 0)
		{
			FoundationEntityId = other.FoundationEntityId;
		}
		if (other.HasFoundationCore)
		{
			HasFoundationCore = other.HasFoundationCore;
		}
		if (other.foundationCoreInfo_ != null)
		{
			if (foundationCoreInfo_ == null)
			{
				FoundationCoreInfo = new FoundationCoreInfo();
			}
			FoundationCoreInfo.MergeFrom(other.FoundationCoreInfo);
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
				if (foundationCoreInfo_ == null)
				{
					FoundationCoreInfo = new FoundationCoreInfo();
				}
				input.ReadMessage((IMessage)(object)FoundationCoreInfo);
				break;
			case 96u:
				FoundationEntityId = input.ReadInt32();
				break;
			case 112u:
				HasFoundationCore = input.ReadBool();
				break;
			}
		}
	}
}
