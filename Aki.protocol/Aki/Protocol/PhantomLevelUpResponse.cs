using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomLevelUpResponse)]
public sealed class PhantomLevelUpResponse : IMessage<PhantomLevelUpResponse>, IMessage, IEquatable<PhantomLevelUpResponse>, IDeepCloneable<PhantomLevelUpResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int UpdateInfoFieldNumber = 12;

	private PhantomItem updateInfo_;

	public const int ItemMapFieldNumber = 6;

	private static readonly Codec<int, int> _map_itemMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 50u);

	private readonly MapField<int, int> itemMap_ = new MapField<int, int>();

	public const int StackSplitInfoFieldNumber = 14;

	private PhantomStackSplitInfo stackSplitInfo_;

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
	public PhantomItem UpdateInfo
	{
		get
		{
			return updateInfo_;
		}
		set
		{
			updateInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackSplitInfo StackSplitInfo
	{
		get
		{
			return stackSplitInfo_;
		}
		set
		{
			stackSplitInfo_ = value;
		}
	}

	public static PhantomLevelUpResponse Create()
	{
		return new PhantomLevelUpResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomLevelUpResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomLevelUpResponse(PhantomLevelUpResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		updateInfo_ = ((other.updateInfo_ != null) ? other.updateInfo_.Clone() : null);
		itemMap_ = other.itemMap_.Clone();
		stackSplitInfo_ = ((other.stackSplitInfo_ != null) ? other.stackSplitInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomLevelUpResponse Clone()
	{
		return new PhantomLevelUpResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomLevelUpResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomLevelUpResponse other)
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
		if (!object.Equals(UpdateInfo, other.UpdateInfo))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (!object.Equals(StackSplitInfo, other.StackSplitInfo))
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
		if (updateInfo_ != null)
		{
			num ^= UpdateInfo.GetHashCode();
		}
		num ^= ((object)ItemMap).GetHashCode();
		if (stackSplitInfo_ != null)
		{
			num ^= StackSplitInfo.GetHashCode();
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
		itemMap_.WriteTo(ref output, _map_itemMap_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		if (updateInfo_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)UpdateInfo);
		}
		if (stackSplitInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)StackSplitInfo);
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
		if (updateInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UpdateInfo);
		}
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (stackSplitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StackSplitInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomLevelUpResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.updateInfo_ != null)
		{
			if (updateInfo_ == null)
			{
				UpdateInfo = new PhantomItem();
			}
			UpdateInfo.MergeFrom(other.UpdateInfo);
		}
		itemMap_.MergeFrom((IDictionary<int, int>)other.itemMap_);
		if (other.stackSplitInfo_ != null)
		{
			if (stackSplitInfo_ == null)
			{
				StackSplitInfo = new PhantomStackSplitInfo();
			}
			StackSplitInfo.MergeFrom(other.StackSplitInfo);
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
			case 50u:
				itemMap_.AddEntriesFrom(ref input, _map_itemMap_codec);
				break;
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 98u:
				if (updateInfo_ == null)
				{
					UpdateInfo = new PhantomItem();
				}
				input.ReadMessage((IMessage)(object)UpdateInfo);
				break;
			case 114u:
				if (stackSplitInfo_ == null)
				{
					StackSplitInfo = new PhantomStackSplitInfo();
				}
				input.ReadMessage((IMessage)(object)StackSplitInfo);
				break;
			}
		}
	}
}
