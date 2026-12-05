using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomPolishResponse)]
public sealed class PhantomPolishResponse : IMessage<PhantomPolishResponse>, IMessage, IEquatable<PhantomPolishResponse>, IDeepCloneable<PhantomPolishResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int UpdateInfoFieldNumber = 8;

	private PhantomItem updateInfo_;

	public const int StackSplitInfoFieldNumber = 2;

	private PhantomStackSplitInfo stackSplitInfo_;

	public const int StackMergeInfosFieldNumber = 5;

	private PhantomStackMergeInfo stackMergeInfos_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackMergeInfo StackMergeInfos
	{
		get
		{
			return stackMergeInfos_;
		}
		set
		{
			stackMergeInfos_ = value;
		}
	}

	public static PhantomPolishResponse Create()
	{
		return new PhantomPolishResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPolishResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPolishResponse(PhantomPolishResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		updateInfo_ = ((other.updateInfo_ != null) ? other.updateInfo_.Clone() : null);
		stackSplitInfo_ = ((other.stackSplitInfo_ != null) ? other.stackSplitInfo_.Clone() : null);
		stackMergeInfos_ = ((other.stackMergeInfos_ != null) ? other.stackMergeInfos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPolishResponse Clone()
	{
		return new PhantomPolishResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomPolishResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomPolishResponse other)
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
		if (!object.Equals(StackSplitInfo, other.StackSplitInfo))
		{
			return false;
		}
		if (!object.Equals(StackMergeInfos, other.StackMergeInfos))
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
		if (stackSplitInfo_ != null)
		{
			num ^= StackSplitInfo.GetHashCode();
		}
		if (stackMergeInfos_ != null)
		{
			num ^= StackMergeInfos.GetHashCode();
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
		if (stackSplitInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)StackSplitInfo);
		}
		if (stackMergeInfos_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)StackMergeInfos);
		}
		if (updateInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)UpdateInfo);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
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
		if (stackSplitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StackSplitInfo);
		}
		if (stackMergeInfos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StackMergeInfos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomPolishResponse other)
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
		if (other.stackSplitInfo_ != null)
		{
			if (stackSplitInfo_ == null)
			{
				StackSplitInfo = new PhantomStackSplitInfo();
			}
			StackSplitInfo.MergeFrom(other.StackSplitInfo);
		}
		if (other.stackMergeInfos_ != null)
		{
			if (stackMergeInfos_ == null)
			{
				StackMergeInfos = new PhantomStackMergeInfo();
			}
			StackMergeInfos.MergeFrom(other.StackMergeInfos);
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
			case 18u:
				if (stackSplitInfo_ == null)
				{
					StackSplitInfo = new PhantomStackSplitInfo();
				}
				input.ReadMessage((IMessage)(object)StackSplitInfo);
				break;
			case 42u:
				if (stackMergeInfos_ == null)
				{
					StackMergeInfos = new PhantomStackMergeInfo();
				}
				input.ReadMessage((IMessage)(object)StackMergeInfos);
				break;
			case 66u:
				if (updateInfo_ == null)
				{
					UpdateInfo = new PhantomItem();
				}
				input.ReadMessage((IMessage)(object)UpdateInfo);
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
