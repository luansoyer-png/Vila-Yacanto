; ModuleID = 'marshal_methods.arm64-v8a.ll'
source_filename = "marshal_methods.arm64-v8a.ll"
target datalayout = "e-m:e-i8:8:32-i16:16:32-i64:64-i128:128-n32:64-S128"
target triple = "aarch64-unknown-linux-android21"

%struct.MarshalMethodName = type {
	i64, ; uint64_t id
	ptr ; char* name
}

%struct.MarshalMethodsManagedClass = type {
	i32, ; uint32_t token
	ptr ; MonoClass klass
}

@assembly_image_cache = dso_local local_unnamed_addr global [45 x ptr] zeroinitializer, align 8

; Each entry maps hash of an assembly name to an index into the `assembly_image_cache` array
@assembly_image_cache_hashes = dso_local local_unnamed_addr constant [90 x i64] [
	i64 120698629574877762, ; 0: Mono.Android => 0x1accec39cafe242 => 44
	i64 750875890346172408, ; 1: System.Threading.Thread => 0xa6ba5a4da7d1ff8 => 38
	i64 1268860745194512059, ; 2: System.Drawing.dll => 0x119be62002c19ebb => 12
	i64 1476839205573959279, ; 3: System.Net.Primitives.dll => 0x147ec96ece9b1e6f => 22
	i64 1513467482682125403, ; 4: Mono.Android.Runtime => 0x1500eaa8245f6c5b => 43
	i64 1537168428375924959, ; 5: System.Threading.Thread.dll => 0x15551e8a954ae0df => 38
	i64 1743969030606105336, ; 6: System.Memory.dll => 0x1833d297e88f2af8 => 18
	i64 1767386781656293639, ; 7: System.Private.Uri.dll => 0x188704e9f5582107 => 29
	i64 1875417405349196092, ; 8: System.Drawing.Primitives => 0x1a06d2319b6c713c => 11
	i64 2102659300918482391, ; 9: System.Drawing.Primitives.dll => 0x1d2e257e6aead5d7 => 11
	i64 2131380267775043911, ; 10: VilaYacanto.Android => 0x1d942f0f9e022947 => 1
	i64 2287834202362508563, ; 11: System.Collections.Concurrent => 0x1fc00515e8ce7513 => 2
	i64 2335503487726329082, ; 12: System.Text.Encodings.Web => 0x2069600c4d9d1cfa => 34
	i64 2497223385847772520, ; 13: System.Runtime => 0x22a7eb7046413568 => 32
	i64 2632269733008246987, ; 14: System.Net.NameResolution => 0x2487b36034f808cb => 20
	i64 3325875462027654285, ; 15: System.Runtime.Numerics => 0x2e27e21c8958b48d => 31
	i64 3328853167529574890, ; 16: System.Net.Sockets.dll => 0x2e327651a008c1ea => 26
	i64 3551103847008531295, ; 17: System.Private.CoreLib.dll => 0x31480e226177735f => 41
	i64 3571415421602489686, ; 18: System.Runtime.dll => 0x319037675df7e556 => 32
	i64 3933965368022646939, ; 19: System.Net.Requests => 0x369840a8bfadc09b => 23
	i64 3966267475168208030, ; 20: System.Memory => 0x370b03412596249e => 18
	i64 4205801962323029395, ; 21: System.ComponentModel.TypeConverter => 0x3a5e0299f7e7ad93 => 7
	i64 4373617458794931033, ; 22: System.IO.Pipes.dll => 0x3cb235e806eb2359 => 16
	i64 4809057822547766521, ; 23: System.Drawing => 0x42bd349c3145ecf9 => 12
	i64 4814660307502931973, ; 24: System.Net.NameResolution.dll => 0x42d11c0a5ee2a005 => 20
	i64 5103417709280584325, ; 25: System.Collections.Specialized => 0x46d2fb5e161b6285 => 4
	i64 5182934613077526976, ; 26: System.Collections.Specialized.dll => 0x47ed7b91fa9009c0 => 4
	i64 5570799893513421663, ; 27: System.IO.Compression.Brotli => 0x4d4f74fcdfa6c35f => 14
	i64 5573260873512690141, ; 28: System.Security.Cryptography.dll => 0x4d58333c6e4ea1dd => 33
	i64 5979151488806146654, ; 29: System.Formats.Asn1 => 0x52fa3699a489d25e => 13
	i64 6222399776351216807, ; 30: System.Text.Json.dll => 0x565a67a0ffe264a7 => 35
	i64 6357457916754632952, ; 31: _Microsoft.Android.Resource.Designer => 0x583a3a4ac2a7a0f8 => 0
	i64 7270811800166795866, ; 32: System.Linq => 0x64e71ccf51a90a5a => 17
	i64 7377312882064240630, ; 33: System.ComponentModel.TypeConverter.dll => 0x66617afac45a2ff6 => 7
	i64 7489048572193775167, ; 34: System.ObjectModel => 0x67ee71ff6b419e3f => 28
	i64 7592577537120840276, ; 35: System.Diagnostics.Process => 0x695e410af5b2aa54 => 10
	i64 7654504624184590948, ; 36: System.Net.Http => 0x6a3a4366801b8264 => 19
	i64 7714652370974252055, ; 37: System.Private.CoreLib => 0x6b0ff375198b9c17 => 41
	i64 8064050204834738623, ; 38: System.Collections.dll => 0x6fe942efa61731bf => 5
	i64 8087206902342787202, ; 39: System.Diagnostics.DiagnosticSource => 0x703b87d46f3aa082 => 9
	i64 8167236081217502503, ; 40: Java.Interop.dll => 0x7157d9f1a9b8fd27 => 42
	i64 8185542183669246576, ; 41: System.Collections => 0x7198e33f4794aa70 => 5
	i64 8264926008854159966, ; 42: System.Diagnostics.Process.dll => 0x72b2ea6a64a3a25e => 10
	i64 8368701292315763008, ; 43: System.Security.Cryptography => 0x7423997c6fd56140 => 33
	i64 8563666267364444763, ; 44: System.Private.Uri => 0x76d841191140ca5b => 29
	i64 8626175481042262068, ; 45: Java.Interop => 0x77b654e585b55834 => 42
	i64 8725526185868997716, ; 46: System.Diagnostics.DiagnosticSource.dll => 0x79174bd613173454 => 9
	i64 9659729154652888475, ; 47: System.Text.RegularExpressions => 0x860e407c9991dd9b => 36
	i64 9702891218465930390, ; 48: System.Collections.NonGeneric.dll => 0x86a79827b2eb3c96 => 3
	i64 9808709177481450983, ; 49: Mono.Android.dll => 0x881f890734e555e7 => 44
	i64 9987319391479314501, ; 50: VilaYacanto.Android.dll => 0x8a9a16124b7eb845 => 1
	i64 10038780035334861115, ; 51: System.Net.Http.dll => 0x8b50e941206af13b => 19
	i64 10236703004850800690, ; 52: System.Net.ServicePoint.dll => 0x8e101325834e4832 => 25
	i64 10785150219063592792, ; 53: System.Net.Primitives => 0x95ac8cfb68830758 => 22
	i64 11485890710487134646, ; 54: System.Runtime.InteropServices => 0x9f6614bf0f8b71b6 => 30
	i64 12040886584167504988, ; 55: System.Net.ServicePoint => 0xa719d28d8e121c5c => 25
	i64 12145679461940342714, ; 56: System.Text.Json => 0xa88e1f1ebcb62fba => 35
	i64 12475113361194491050, ; 57: _Microsoft.Android.Resource.Designer.dll => 0xad2081818aba1caa => 0
	i64 12550732019250633519, ; 58: System.IO.Compression => 0xae2d28465e8e1b2f => 15
	i64 12835242264250840079, ; 59: System.IO.Pipes => 0xb21ff0d5d6c0740f => 16
	i64 12859557719246324186, ; 60: System.Net.WebHeaderCollection.dll => 0xb276539ce04f41da => 27
	i64 13343850469010654401, ; 61: Mono.Android.Runtime.dll => 0xb92ee14d854f44c1 => 43
	i64 13717397318615465333, ; 62: System.ComponentModel.Primitives.dll => 0xbe5dfc2ef2f87d75 => 6
	i64 13881769479078963060, ; 63: System.Console.dll => 0xc0a5f3cade5c6774 => 8
	i64 14125464355221830302, ; 64: System.Threading.dll => 0xc407bafdbc707a9e => 39
	i64 14461014870687870182, ; 65: System.Net.Requests.dll => 0xc8afd8683afdece6 => 23
	i64 14551742072151931844, ; 66: System.Text.Encodings.Web.dll => 0xc9f22c50f1b8fbc4 => 34
	i64 14984936317414011727, ; 67: System.Net.WebHeaderCollection => 0xcff5302fe54ff34f => 27
	i64 14987728460634540364, ; 68: System.IO.Compression.dll => 0xcfff1ba06622494c => 15
	i64 15015154896917945444, ; 69: System.Net.Security.dll => 0xd0608bd33642dc64 => 24
	i64 15076659072870671916, ; 70: System.ObjectModel.dll => 0xd13b0d8c1620662c => 28
	i64 15115185479366240210, ; 71: System.IO.Compression.Brotli.dll => 0xd1c3ed1c1bc467d2 => 14
	i64 15133485256822086103, ; 72: System.Linq.dll => 0xd204f0a9127dd9d7 => 17
	i64 15527772828719725935, ; 73: System.Console => 0xd77dbb1e38cd3d6f => 8
	i64 15557562860424774966, ; 74: System.Net.Sockets => 0xd7e790fe7a6dc536 => 26
	i64 15609085926864131306, ; 75: System.dll => 0xd89e9cf3334914ea => 40
	i64 15847085070278954535, ; 76: System.Threading.Channels.dll => 0xdbec27e8f35f8e27 => 37
	i64 16018552496348375205, ; 77: System.Net.NetworkInformation.dll => 0xde4d54a020caa8a5 => 21
	i64 16154507427712707110, ; 78: System => 0xe03056ea4e39aa26 => 40
	i64 16219561732052121626, ; 79: System.Net.Security => 0xe1177575db7c781a => 24
	i64 16454459195343277943, ; 80: System.Net.NetworkInformation => 0xe459fb756d988f77 => 21
	i64 16890310621557459193, ; 81: System.Text.RegularExpressions.dll => 0xea66700587f088f9 => 36
	i64 17008137082415910100, ; 82: System.Collections.NonGeneric => 0xec090a90408c8cd4 => 3
	i64 17062143951396181894, ; 83: System.ComponentModel.Primitives => 0xecc8e986518c9786 => 6
	i64 17118171214553292978, ; 84: System.Threading.Channels => 0xed8ff6060fc420b2 => 37
	i64 17712670374920797664, ; 85: System.Runtime.InteropServices.dll => 0xf5d00bdc38bd3de0 => 30
	i64 17777860260071588075, ; 86: System.Runtime.Numerics.dll => 0xf6b7a5b72419c0eb => 31
	i64 18025913125965088385, ; 87: System.Threading => 0xfa28e87b91334681 => 39
	i64 18146411883821974900, ; 88: System.Formats.Asn1.dll => 0xfbd50176eb22c574 => 13
	i64 18245806341561545090 ; 89: System.Collections.Concurrent.dll => 0xfd3620327d587182 => 2
], align 8

@assembly_image_cache_indices = dso_local local_unnamed_addr constant [90 x i32] [
	i32 44, ; 0
	i32 38, ; 1
	i32 12, ; 2
	i32 22, ; 3
	i32 43, ; 4
	i32 38, ; 5
	i32 18, ; 6
	i32 29, ; 7
	i32 11, ; 8
	i32 11, ; 9
	i32 1, ; 10
	i32 2, ; 11
	i32 34, ; 12
	i32 32, ; 13
	i32 20, ; 14
	i32 31, ; 15
	i32 26, ; 16
	i32 41, ; 17
	i32 32, ; 18
	i32 23, ; 19
	i32 18, ; 20
	i32 7, ; 21
	i32 16, ; 22
	i32 12, ; 23
	i32 20, ; 24
	i32 4, ; 25
	i32 4, ; 26
	i32 14, ; 27
	i32 33, ; 28
	i32 13, ; 29
	i32 35, ; 30
	i32 0, ; 31
	i32 17, ; 32
	i32 7, ; 33
	i32 28, ; 34
	i32 10, ; 35
	i32 19, ; 36
	i32 41, ; 37
	i32 5, ; 38
	i32 9, ; 39
	i32 42, ; 40
	i32 5, ; 41
	i32 10, ; 42
	i32 33, ; 43
	i32 29, ; 44
	i32 42, ; 45
	i32 9, ; 46
	i32 36, ; 47
	i32 3, ; 48
	i32 44, ; 49
	i32 1, ; 50
	i32 19, ; 51
	i32 25, ; 52
	i32 22, ; 53
	i32 30, ; 54
	i32 25, ; 55
	i32 35, ; 56
	i32 0, ; 57
	i32 15, ; 58
	i32 16, ; 59
	i32 27, ; 60
	i32 43, ; 61
	i32 6, ; 62
	i32 8, ; 63
	i32 39, ; 64
	i32 23, ; 65
	i32 34, ; 66
	i32 27, ; 67
	i32 15, ; 68
	i32 24, ; 69
	i32 28, ; 70
	i32 14, ; 71
	i32 17, ; 72
	i32 8, ; 73
	i32 26, ; 74
	i32 40, ; 75
	i32 37, ; 76
	i32 21, ; 77
	i32 40, ; 78
	i32 24, ; 79
	i32 21, ; 80
	i32 36, ; 81
	i32 3, ; 82
	i32 6, ; 83
	i32 37, ; 84
	i32 30, ; 85
	i32 31, ; 86
	i32 39, ; 87
	i32 13, ; 88
	i32 2 ; 89
], align 4

@marshal_methods_number_of_classes = dso_local local_unnamed_addr constant i32 0, align 4

@marshal_methods_class_cache = dso_local local_unnamed_addr global [0 x %struct.MarshalMethodsManagedClass] zeroinitializer, align 8

; Names of classes in which marshal methods reside
@mm_class_names = dso_local local_unnamed_addr constant [0 x ptr] zeroinitializer, align 8

@mm_method_names = dso_local local_unnamed_addr constant [1 x %struct.MarshalMethodName] [
	%struct.MarshalMethodName {
		i64 0, ; id 0x0; name: 
		ptr @.MarshalMethodName.0_name; char* name
	} ; 0
], align 8

; get_function_pointer (uint32_t mono_image_index, uint32_t class_index, uint32_t method_token, void*& target_ptr)
@get_function_pointer = internal dso_local unnamed_addr global ptr null, align 8

; Functions

; Function attributes: "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nofree norecurse nosync nounwind "stack-protector-buffer-size"="8" uwtable willreturn
define void @xamarin_app_init(ptr nocapture noundef readnone %env, ptr noundef %fn) local_unnamed_addr #0
{
	%fnIsNull = icmp eq ptr %fn, null
	br i1 %fnIsNull, label %1, label %2

1: ; preds = %0
	%putsResult = call noundef i32 @puts(ptr @.str.0)
	call void @abort()
	unreachable 

2: ; preds = %1, %0
	store ptr %fn, ptr @get_function_pointer, align 8, !tbaa !3
	ret void
}

; Strings
@.str.0 = private unnamed_addr constant [40 x i8] c"get_function_pointer MUST be specified\0A\00", align 1

;MarshalMethodName
@.MarshalMethodName.0_name = private unnamed_addr constant [1 x i8] c"\00", align 1

; External functions

; Function attributes: "no-trapping-math"="true" noreturn nounwind "stack-protector-buffer-size"="8"
declare void @abort() local_unnamed_addr #2

; Function attributes: nofree nounwind
declare noundef i32 @puts(ptr noundef) local_unnamed_addr #1
attributes #0 = { "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nofree norecurse nosync nounwind "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+fix-cortex-a53-835769,+neon,+outline-atomics,+v8a" uwtable willreturn }
attributes #1 = { nofree nounwind }
attributes #2 = { "no-trapping-math"="true" noreturn nounwind "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+fix-cortex-a53-835769,+neon,+outline-atomics,+v8a" }

; Metadata
!llvm.module.flags = !{!0, !1, !7, !8, !9, !10}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!"Xamarin.Android remotes/origin/release/8.0.4xx @ 82d8938cf80f6d5fa6c28529ddfbdb753d805ab4"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
!7 = !{i32 1, !"branch-target-enforcement", i32 0}
!8 = !{i32 1, !"sign-return-address", i32 0}
!9 = !{i32 1, !"sign-return-address-all", i32 0}
!10 = !{i32 1, !"sign-return-address-with-bkey", i32 0}
