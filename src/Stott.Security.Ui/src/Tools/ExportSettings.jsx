import { useState } from 'react';
import { httpGet } from '../Common/httpClient';
import PropTypes from 'prop-types';
import { Button, Card, Modal } from 'react-bootstrap';
import ContextSelector from '../Common/ContextSelector';

function ExportSettings(props) {

    const [showModal, setShowModal] = useState(false);
    const [siteId, setSiteId] = useState(null);
    const [siteName, setSiteName] = useState(null);
    const [hostName, setHostName] = useState(null);

    const handleContextChange = (newSiteId, newHostName, newSiteName) => {
        setSiteId(newSiteId);
        setHostName(newHostName);
        setSiteName(newSiteName);
    };

    const handleShowFailureToast = (title, description) => props.showToastNotificationEvent && props.showToastNotificationEvent(false, title, description);

    const downloadFile = ({ data, fileName, fileType }) => {
        const blob = new Blob([data], { type: fileType });
        const a = document.createElement('a');
        a.download = fileName;
        a.href = window.URL.createObjectURL(blob);
        const clickEvt = new MouseEvent('click', {
          view: window,
          bubbles: true,
          cancelable: true,
        });
        a.dispatchEvent(clickEvt);
        a.remove();
    }

    const getSettings = async () => {
        const params = {};
        if (siteId) params.siteId = siteId;
        if (hostName) params.hostName = hostName;

        await httpGet(import.meta.env.VITE_TOOLS_EXPORT, params)
            .then((response) => {
                downloadFile({
                    data: JSON.stringify(response.data),
                    fileName: 'stott-security-settings.json',
                    fileType: 'text/json',
                });
                setShowModal(false);
            },
            () => {
                handleShowFailureToast("Error", "Failed to retrieve settings to export.");
            });
    }

    const handleOpenModal = () => { setShowModal(true); };
    const handleCloseModal = () => { setShowModal(false); };

    return (
        <>
            <Card className='my-3'>
                <Card.Body>
                    <Card.Text className='mb-3'>Export all CSP, CORS and other security headers for a selected context.</Card.Text>
                    <Button variant='success' onClick={handleOpenModal}>Export Settings</Button>
                </Card.Body>
            </Card>
            <Modal show={showModal} onHide={handleCloseModal} size='lg'>
                <Modal.Header closeButton className="py-2">
                    <Modal.Title>Export Settings</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    <p>Select a source site and/or Host Name context to export settings for.</p>
                    <ContextSelector siteId={siteId} siteName={siteName} hostName={hostName} onContextChange={handleContextChange} />
                </Modal.Body>
                <Modal.Footer>
                    <Button variant='success' onClick={getSettings}>Export</Button>
                    <Button variant='danger' onClick={handleCloseModal}>Cancel</Button>
                </Modal.Footer>
            </Modal>
        </>
    )
}

ExportSettings.propTypes = {
    showToastNotificationEvent: PropTypes.func
};

export default ExportSettings;
