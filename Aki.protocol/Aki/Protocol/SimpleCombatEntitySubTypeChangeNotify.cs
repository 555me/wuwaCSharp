using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SimpleCombatEntitySubTypeChangeNotify)]
public sealed class SimpleCombatEntitySubTypeChangeNotify : IMessage<SimpleCombatEntitySubTypeChangeNotify>, IMessage, IEquatable<SimpleCombatEntitySubTypeChangeNotify>, IDeepCloneable<SimpleCombatEntitySubTypeChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 9;

	private long entityId_;

	public const int NewComponentDataFieldNumber = 13;

	private SimpleCombatComponentPb newComponentData_;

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
	public SimpleCombatComponentPb NewComponentData
	{
		get
		{
			return newComponentData_;
		}
		set
		{
			newComponentData_ = value;
		}
	}

	public static SimpleCombatEntitySubTypeChangeNotify Create()
	{
		return new SimpleCombatEntitySubTypeChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntitySubTypeChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntitySubTypeChangeNotify(SimpleCombatEntitySubTypeChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		newComponentData_ = ((other.newComponentData_ != null) ? other.newComponentData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatEntitySubTypeChangeNotify Clone()
	{
		return new SimpleCombatEntitySubTypeChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleCombatEntitySubTypeChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleCombatEntitySubTypeChangeNotify other)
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
		if (!object.Equals(NewComponentData, other.NewComponentData))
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
		if (newComponentData_ != null)
		{
			num ^= NewComponentData.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(EntityId);
		}
		if (newComponentData_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)NewComponentData);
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
		if (newComponentData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewComponentData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleCombatEntitySubTypeChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.newComponentData_ != null)
		{
			if (newComponentData_ == null)
			{
				NewComponentData = new SimpleCombatComponentPb();
			}
			NewComponentData.MergeFrom(other.NewComponentData);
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
			case 72u:
				EntityId = input.ReadInt64();
				break;
			case 106u:
				if (newComponentData_ == null)
				{
					NewComponentData = new SimpleCombatComponentPb();
				}
				input.ReadMessage((IMessage)(object)NewComponentData);
				break;
			}
		}
	}
}
