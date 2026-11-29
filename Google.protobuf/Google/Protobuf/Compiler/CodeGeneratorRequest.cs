using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.Compiler;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CodeGeneratorRequest : IMessage<CodeGeneratorRequest>, IMessage, IEquatable<CodeGeneratorRequest>, IDeepCloneable<CodeGeneratorRequest>, IBufferMessage
{
	private static readonly MessageParser<CodeGeneratorRequest> _parser = new MessageParser<CodeGeneratorRequest>(() => new CodeGeneratorRequest());

	private UnknownFieldSet _unknownFields;

	public const int FileToGenerateFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_fileToGenerate_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> fileToGenerate_ = new RepeatedField<string>();

	public const int ParameterFieldNumber = 2;

	private static readonly string ParameterDefaultValue = "";

	private string parameter_;

	public const int ProtoFileFieldNumber = 15;

	private static readonly FieldCodec<FileDescriptorProto> _repeated_protoFile_codec = FieldCodec.ForMessage(122u, FileDescriptorProto.Parser);

	private readonly RepeatedField<FileDescriptorProto> protoFile_ = new RepeatedField<FileDescriptorProto>();

	public const int SourceFileDescriptorsFieldNumber = 17;

	private static readonly FieldCodec<FileDescriptorProto> _repeated_sourceFileDescriptors_codec = FieldCodec.ForMessage(138u, FileDescriptorProto.Parser);

	private readonly RepeatedField<FileDescriptorProto> sourceFileDescriptors_ = new RepeatedField<FileDescriptorProto>();

	public const int CompilerVersionFieldNumber = 3;

	private Version compilerVersion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CodeGeneratorRequest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PluginReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> FileToGenerate => fileToGenerate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Parameter
	{
		get
		{
			return parameter_ ?? ParameterDefaultValue;
		}
		set
		{
			parameter_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasParameter => parameter_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FileDescriptorProto> ProtoFile => protoFile_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FileDescriptorProto> SourceFileDescriptors => sourceFileDescriptors_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Version CompilerVersion
	{
		get
		{
			return compilerVersion_;
		}
		set
		{
			compilerVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CodeGeneratorRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CodeGeneratorRequest(CodeGeneratorRequest other)
		: this()
	{
		fileToGenerate_ = other.fileToGenerate_.Clone();
		parameter_ = other.parameter_;
		protoFile_ = other.protoFile_.Clone();
		sourceFileDescriptors_ = other.sourceFileDescriptors_.Clone();
		compilerVersion_ = ((other.compilerVersion_ != null) ? other.compilerVersion_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CodeGeneratorRequest Clone()
	{
		return new CodeGeneratorRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearParameter()
	{
		parameter_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CodeGeneratorRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CodeGeneratorRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fileToGenerate_.Equals(other.fileToGenerate_))
		{
			return false;
		}
		if (Parameter != other.Parameter)
		{
			return false;
		}
		if (!protoFile_.Equals(other.protoFile_))
		{
			return false;
		}
		if (!sourceFileDescriptors_.Equals(other.sourceFileDescriptors_))
		{
			return false;
		}
		if (!object.Equals(CompilerVersion, other.CompilerVersion))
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
		num ^= fileToGenerate_.GetHashCode();
		if (HasParameter)
		{
			num ^= Parameter.GetHashCode();
		}
		num ^= protoFile_.GetHashCode();
		num ^= sourceFileDescriptors_.GetHashCode();
		if (compilerVersion_ != null)
		{
			num ^= CompilerVersion.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		fileToGenerate_.WriteTo(ref output, _repeated_fileToGenerate_codec);
		if (HasParameter)
		{
			output.WriteRawTag(18);
			output.WriteString(Parameter);
		}
		if (compilerVersion_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(CompilerVersion);
		}
		protoFile_.WriteTo(ref output, _repeated_protoFile_codec);
		sourceFileDescriptors_.WriteTo(ref output, _repeated_sourceFileDescriptors_codec);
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
		num += fileToGenerate_.CalculateSize(_repeated_fileToGenerate_codec);
		if (HasParameter)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Parameter);
		}
		num += protoFile_.CalculateSize(_repeated_protoFile_codec);
		num += sourceFileDescriptors_.CalculateSize(_repeated_sourceFileDescriptors_codec);
		if (compilerVersion_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CompilerVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodeGeneratorRequest other)
	{
		if (other == null)
		{
			return;
		}
		fileToGenerate_.Add(other.fileToGenerate_);
		if (other.HasParameter)
		{
			Parameter = other.Parameter;
		}
		protoFile_.Add(other.protoFile_);
		sourceFileDescriptors_.Add(other.sourceFileDescriptors_);
		if (other.compilerVersion_ != null)
		{
			if (compilerVersion_ == null)
			{
				CompilerVersion = new Version();
			}
			CompilerVersion.MergeFrom(other.CompilerVersion);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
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
				fileToGenerate_.AddEntriesFrom(ref input, _repeated_fileToGenerate_codec);
				break;
			case 18u:
				Parameter = input.ReadString();
				break;
			case 26u:
				if (compilerVersion_ == null)
				{
					CompilerVersion = new Version();
				}
				input.ReadMessage(CompilerVersion);
				break;
			case 122u:
				protoFile_.AddEntriesFrom(ref input, _repeated_protoFile_codec);
				break;
			case 138u:
				sourceFileDescriptors_.AddEntriesFrom(ref input, _repeated_sourceFileDescriptors_codec);
				break;
			}
		}
	}
}
