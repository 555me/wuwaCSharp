using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LoadCalabashSkinInfoResponse)]
public sealed class LoadCalabashSkinInfoResponse : IMessage<LoadCalabashSkinInfoResponse>, IMessage, IEquatable<LoadCalabashSkinInfoResponse>, IDeepCloneable<LoadCalabashSkinInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 4;

	private ErrorCode errorCode_;

	public const int EquipSkinIdFieldNumber = 10;

	private int equipSkinId_;

	public const int SkinItemIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_skinItemIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> skinItemIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EquipSkinId
	{
		get
		{
			return equipSkinId_;
		}
		set
		{
			equipSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkinItemIds => skinItemIds_;

	public static LoadCalabashSkinInfoResponse Create()
	{
		return new LoadCalabashSkinInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadCalabashSkinInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadCalabashSkinInfoResponse(LoadCalabashSkinInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		equipSkinId_ = other.equipSkinId_;
		skinItemIds_ = other.skinItemIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadCalabashSkinInfoResponse Clone()
	{
		return new LoadCalabashSkinInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LoadCalabashSkinInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LoadCalabashSkinInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (EquipSkinId != other.EquipSkinId)
		{
			return false;
		}
		if (!skinItemIds_.Equals(other.skinItemIds_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (EquipSkinId != 0)
		{
			num ^= EquipSkinId.GetHashCode();
		}
		num ^= ((object)skinItemIds_).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ErrorCode);
		}
		skinItemIds_.WriteTo(ref output, _repeated_skinItemIds_codec);
		if (EquipSkinId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(EquipSkinId);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (EquipSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipSkinId);
		}
		num += skinItemIds_.CalculateSize(_repeated_skinItemIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LoadCalabashSkinInfoResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.EquipSkinId != 0)
			{
				EquipSkinId = other.EquipSkinId;
			}
			skinItemIds_.Add((IEnumerable<int>)other.skinItemIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 32u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
			case 74u:
				skinItemIds_.AddEntriesFrom(ref input, _repeated_skinItemIds_codec);
				break;
			case 80u:
				EquipSkinId = input.ReadInt32();
				break;
			}
		}
	}
}
