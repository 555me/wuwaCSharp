using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AddCombineEntitiesRelationNotify)]
public sealed class AddCombineEntitiesRelationNotify : IMessage<AddCombineEntitiesRelationNotify>, IMessage, IEquatable<AddCombineEntitiesRelationNotify>, IDeepCloneable<AddCombineEntitiesRelationNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombinePartInfoFieldNumber = 13;

	private CombinePartInfo combinePartInfo_;

	public const int TargetEntityFieldNumber = 3;

	private long targetEntity_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombinePartInfo CombinePartInfo
	{
		get
		{
			return combinePartInfo_;
		}
		set
		{
			combinePartInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntity
	{
		get
		{
			return targetEntity_;
		}
		set
		{
			targetEntity_ = value;
		}
	}

	public static AddCombineEntitiesRelationNotify Create()
	{
		return new AddCombineEntitiesRelationNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddCombineEntitiesRelationNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddCombineEntitiesRelationNotify(AddCombineEntitiesRelationNotify other)
		: this()
	{
		combinePartInfo_ = ((other.combinePartInfo_ != null) ? other.combinePartInfo_.Clone() : null);
		targetEntity_ = other.targetEntity_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddCombineEntitiesRelationNotify Clone()
	{
		return new AddCombineEntitiesRelationNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AddCombineEntitiesRelationNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AddCombineEntitiesRelationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombinePartInfo, other.CombinePartInfo))
		{
			return false;
		}
		if (TargetEntity != other.TargetEntity)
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
		if (combinePartInfo_ != null)
		{
			num ^= CombinePartInfo.GetHashCode();
		}
		if (TargetEntity != 0L)
		{
			num ^= TargetEntity.GetHashCode();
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
		if (TargetEntity != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(TargetEntity);
		}
		if (combinePartInfo_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)CombinePartInfo);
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
		if (combinePartInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombinePartInfo);
		}
		if (TargetEntity != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntity);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AddCombineEntitiesRelationNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combinePartInfo_ != null)
		{
			if (combinePartInfo_ == null)
			{
				CombinePartInfo = new CombinePartInfo();
			}
			CombinePartInfo.MergeFrom(other.CombinePartInfo);
		}
		if (other.TargetEntity != 0L)
		{
			TargetEntity = other.TargetEntity;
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
			case 24u:
				TargetEntity = input.ReadInt64();
				break;
			case 106u:
				if (combinePartInfo_ == null)
				{
					CombinePartInfo = new CombinePartInfo();
				}
				input.ReadMessage((IMessage)(object)CombinePartInfo);
				break;
			}
		}
	}
}
