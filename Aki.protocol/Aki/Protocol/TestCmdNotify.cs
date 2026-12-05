using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TestCmdNotify)]
public sealed class TestCmdNotify : IMessage<TestCmdNotify>, IMessage, IEquatable<TestCmdNotify>, IDeepCloneable<TestCmdNotify>, IBufferMessage
{
	public enum CmdOneofCase
	{
		None = 0,
		Request = 5,
		Gm = 15,
		Complete = 4
	}

	private UnknownFieldSet _unknownFields;

	public const int RequestFieldNumber = 5;

	public const int GmFieldNumber = 15;

	public const int CompleteFieldNumber = 4;

	private object cmd_;

	private CmdOneofCase cmdCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdRequestParams Request
	{
		get
		{
			if (cmdCase_ != CmdOneofCase.Request)
			{
				return null;
			}
			return (TestCmdRequestParams)cmd_;
		}
		set
		{
			cmd_ = value;
			cmdCase_ = ((value != null) ? CmdOneofCase.Request : CmdOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdGmParams Gm
	{
		get
		{
			if (cmdCase_ != CmdOneofCase.Gm)
			{
				return null;
			}
			return (TestCmdGmParams)cmd_;
		}
		set
		{
			cmd_ = value;
			cmdCase_ = ((value != null) ? CmdOneofCase.Gm : CmdOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdCompleteParams Complete
	{
		get
		{
			if (cmdCase_ != CmdOneofCase.Complete)
			{
				return null;
			}
			return (TestCmdCompleteParams)cmd_;
		}
		set
		{
			cmd_ = value;
			cmdCase_ = ((value != null) ? CmdOneofCase.Complete : CmdOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CmdOneofCase CmdCase => cmdCase_;

	public static TestCmdNotify Create()
	{
		return new TestCmdNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdNotify(TestCmdNotify other)
		: this()
	{
		switch (other.CmdCase)
		{
		case CmdOneofCase.Request:
			Request = other.Request.Clone();
			break;
		case CmdOneofCase.Gm:
			Gm = other.Gm.Clone();
			break;
		case CmdOneofCase.Complete:
			Complete = other.Complete.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestCmdNotify Clone()
	{
		return new TestCmdNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCmd()
	{
		cmdCase_ = CmdOneofCase.None;
		cmd_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TestCmdNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TestCmdNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Request, other.Request))
		{
			return false;
		}
		if (!object.Equals(Gm, other.Gm))
		{
			return false;
		}
		if (!object.Equals(Complete, other.Complete))
		{
			return false;
		}
		if (CmdCase != other.CmdCase)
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
		if (cmdCase_ == CmdOneofCase.Request)
		{
			num ^= Request.GetHashCode();
		}
		if (cmdCase_ == CmdOneofCase.Gm)
		{
			num ^= Gm.GetHashCode();
		}
		if (cmdCase_ == CmdOneofCase.Complete)
		{
			num ^= Complete.GetHashCode();
		}
		num ^= (int)cmdCase_;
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
		if (cmdCase_ == CmdOneofCase.Complete)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Complete);
		}
		if (cmdCase_ == CmdOneofCase.Request)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Request);
		}
		if (cmdCase_ == CmdOneofCase.Gm)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Gm);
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
		if (cmdCase_ == CmdOneofCase.Request)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Request);
		}
		if (cmdCase_ == CmdOneofCase.Gm)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Gm);
		}
		if (cmdCase_ == CmdOneofCase.Complete)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Complete);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TestCmdNotify other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.CmdCase)
		{
		case CmdOneofCase.Request:
			if (Request == null)
			{
				Request = new TestCmdRequestParams();
			}
			Request.MergeFrom(other.Request);
			break;
		case CmdOneofCase.Gm:
			if (Gm == null)
			{
				Gm = new TestCmdGmParams();
			}
			Gm.MergeFrom(other.Gm);
			break;
		case CmdOneofCase.Complete:
			if (Complete == null)
			{
				Complete = new TestCmdCompleteParams();
			}
			Complete.MergeFrom(other.Complete);
			break;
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
			case 34u:
			{
				TestCmdCompleteParams testCmdCompleteParams = new TestCmdCompleteParams();
				if (cmdCase_ == CmdOneofCase.Complete)
				{
					testCmdCompleteParams.MergeFrom(Complete);
				}
				input.ReadMessage((IMessage)(object)testCmdCompleteParams);
				Complete = testCmdCompleteParams;
				break;
			}
			case 42u:
			{
				TestCmdRequestParams testCmdRequestParams = new TestCmdRequestParams();
				if (cmdCase_ == CmdOneofCase.Request)
				{
					testCmdRequestParams.MergeFrom(Request);
				}
				input.ReadMessage((IMessage)(object)testCmdRequestParams);
				Request = testCmdRequestParams;
				break;
			}
			case 122u:
			{
				TestCmdGmParams testCmdGmParams = new TestCmdGmParams();
				if (cmdCase_ == CmdOneofCase.Gm)
				{
					testCmdGmParams.MergeFrom(Gm);
				}
				input.ReadMessage((IMessage)(object)testCmdGmParams);
				Gm = testCmdGmParams;
				break;
			}
			}
		}
	}
}
