using Dicom;
using Dicom.Network;
using System;
using System.Drawing;

namespace AlabsiDicomPrinter
{
    public class DicomPrintService : DicomService, IDicomServiceProvider, IDicomCStoreProvider
    {
        public DicomPrintService(INetworkStream stream, System.Text.Encoding fallbackEncoding, Logger log)
            : base(stream, fallbackEncoding, log) { }

        public void OnReceiveAssociationRequest(DicomAssociation association)
        {
            foreach (var pc in association.PresentationContexts)
            {
                pc.AcceptTransferSyntaxes(DicomTransferSyntax.ImplicitVRLittleEndian);
            }
            SendAssociationAccept(association);
        }

        public void OnReceiveAssociationReleaseRequest()
        {
            SendAssociationReleaseResponse();
        }

        public void OnReceiveAbort(DicomAbortSource source, DicomAbortReason reason) { }
        public void OnConnectionClosed(Exception exception) { }

        public DicomCStoreResponse OnCStoreRequest(DicomCStoreRequest request)
        {
            var image = new DicomImage(request.File.Dataset);

            using (var bitmap = image.RenderImage().AsClonedBitmap())
            {
                PrinterManager.Print(bitmap);
            }

            return new DicomCStoreResponse(request, DicomStatus.Success);
        }
    }
}