package crc643ed84fd1f1dfedcf;


public class LicenseGateView
	extends android.widget.FrameLayout
	implements
		mono.android.IGCUserPeer
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"";
		mono.android.Runtime.register ("VilaYacanto.AndroidApp.LicenseGateView, VilaYacanto.Android", LicenseGateView.class, __md_methods);
	}


	public LicenseGateView (android.content.Context p0, android.util.AttributeSet p1, int p2)
	{
		super (p0, p1, p2);
		if (getClass () == LicenseGateView.class) {
			mono.android.TypeManager.Activate ("VilaYacanto.AndroidApp.LicenseGateView, VilaYacanto.Android", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android:System.Int32, System.Private.CoreLib", this, new java.lang.Object[] { p0, p1, p2 });
		}
	}


	public LicenseGateView (android.content.Context p0, android.util.AttributeSet p1)
	{
		super (p0, p1);
		if (getClass () == LicenseGateView.class) {
			mono.android.TypeManager.Activate ("VilaYacanto.AndroidApp.LicenseGateView, VilaYacanto.Android", "Android.Content.Context, Mono.Android:Android.Util.IAttributeSet, Mono.Android", this, new java.lang.Object[] { p0, p1 });
		}
	}


	public LicenseGateView (android.content.Context p0)
	{
		super (p0);
		if (getClass () == LicenseGateView.class) {
			mono.android.TypeManager.Activate ("VilaYacanto.AndroidApp.LicenseGateView, VilaYacanto.Android", "Android.Content.Context, Mono.Android", this, new java.lang.Object[] { p0 });
		}
	}

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
