import PropTypes from 'prop-types';
import { Container } from 'react-bootstrap';
import ExportSettings from './ExportSettings';
import ImportSettings from './ImportSettings';
import DeleteViolationReports from './DeleteViolationReports';

function ToolsContainer(props) {
    
    const handleShowToastNotification = (isSuccess, title, description) => props.showToastNotificationEvent && props.showToastNotificationEvent(isSuccess, title, description);

    return (
        <Container fluid='md'>
            <ExportSettings showToastNotificationEvent={handleShowToastNotification}></ExportSettings>
            <ImportSettings showToastNotificationEvent={handleShowToastNotification}></ImportSettings>
            <DeleteViolationReports showToastNotificationEvent={handleShowToastNotification}></DeleteViolationReports>
        </Container>
    )
}

ToolsContainer.propTypes = {
    showToastNotificationEvent: PropTypes.func
};

export default ToolsContainer;
