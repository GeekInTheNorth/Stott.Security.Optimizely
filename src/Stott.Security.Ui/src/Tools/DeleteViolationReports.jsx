import { useState } from 'react';
import PropTypes from 'prop-types';
import { Button, Form, Modal } from 'react-bootstrap';
import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';
import { format } from 'date-fns';
import { httpDelete } from '../Common/httpClient';

function DeleteViolationReports(props) {

    const [showModal, setShowModal] = useState(false);
    const [selectedDate, setSelectedDate] = useState(new Date());

    const handleShowSuccessToast = (title, description) => props.showToastNotificationEvent && props.showToastNotificationEvent(true, title, description);
    const handleShowFailureToast = (title, description) => props.showToastNotificationEvent && props.showToastNotificationEvent(false, title, description);

    const handleOpenModal = () => {
        setSelectedDate(new Date());
        setShowModal(true);
    };

    const handleCloseModal = () => { setShowModal(false); };

    const handleDelete = async () => {
        if (!selectedDate) {
            return;
        }

        // Send a plain local date rather than a Date object: the http client would serialise a Date
        // with toISOString(), which shifts local midnight into the previous day when ahead of UTC.
        const params = { beforeDate: format(selectedDate, 'yyyy-MM-dd') };

        await httpDelete(import.meta.env.VITE_VIOLATIONREPORT_DELETE_URL, params)
            .then((response) => {
                const deletedCount = response.data && typeof response.data.deletedCount === 'number' ? response.data.deletedCount : 0;
                handleShowSuccessToast('Delete CSP Violation Reports', `${deletedCount} CSP violation report(s) were deleted.`);
                setShowModal(false);
            },
            () => {
                handleShowFailureToast('Delete CSP Violation Reports', 'Failed to delete CSP violation reports.');
                setShowModal(false);
            });
    };

    return (
        <>
            <div className='my-4'>
                <label className='form-label'>Delete CSP Violation Reports that were last reported on or before a specific date.</label><br />
                <Button variant='danger' onClick={handleOpenModal}>Delete Reports</Button>
                <div className='form-text'>Use this to remove violation reports that contain undesirable values, such as personal data within a URL. Reports are matched on the date they were last reported and cannot be recovered once deleted.</div>
            </div>
            <Modal show={showModal} onHide={handleCloseModal} size='lg'>
                <Modal.Header closeButton className='py-2'>
                    <Modal.Title>Delete CSP Violation Reports</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    <p>All CSP violation reports, across every application and host, that were last reported on or before the selected date will be permanently deleted.</p>
                    <Form.Group>
                        <Form.Label htmlFor='deleteViolationsBeforeDate' className='d-block'>Delete reports on or before</Form.Label>
                        <DatePicker
                            id='deleteViolationsBeforeDate'
                            selected={selectedDate}
                            onChange={(date) => setSelectedDate(date)}
                            maxDate={new Date()}
                            className='form-control'
                            dateFormat='do MMM yyyy' />
                    </Form.Group>
                </Modal.Body>
                <Modal.Footer>
                    <Button variant='danger' onClick={handleDelete} disabled={!selectedDate}>Confirm Delete</Button>
                    <Button variant='secondary' onClick={handleCloseModal}>Cancel</Button>
                </Modal.Footer>
            </Modal>
        </>
    );
}

DeleteViolationReports.propTypes = {
    showToastNotificationEvent: PropTypes.func
};

export default DeleteViolationReports;
