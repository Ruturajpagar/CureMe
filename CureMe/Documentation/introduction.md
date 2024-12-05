# Welcome to the CureMe Doctor Appointment System

This is a comprehensive Doctor Appointment System designed to facilitate easy access to medical consultations through online appointments. Our platform connects patients with verified doctors across various specialties, making it simple to find the right care when needed.

## Key Features

### 1. **Patient Role**
   - **Register & Login**: Patients can easily create an account and log in to access the system.
   - **Submit Health Concerns**: After logging in, patients can submit a description of their health issues (e.g., "high fever and headache").
   - **AI-Powered Diagnosis**: The description is processed through the ChatGPT API, which predicts potential diseases, symptoms, disease categories and suggests possible home remedies.
   - **Doctor Categories**: Based on the AI's category prediction, patients are shown a list of doctor with same categories, such as:
     - General Practitioner
     - Neurologist
     - Oncologist
     - And more...
   - **Book Appointments**: Patients can choose from the doctor list by specialty and book an appointment directly with a doctor.
   - **Appointment Confirmation**: Once booked, the doctor is notified via email and will approve or reject the appointment. The patient receives a notification of the doctor's decision.

### 2. **Doctor Role**
   - **Verified Doctors**: Doctors need to be verified before they can accept appointments. The verification process includes filling out a form and scheduling a meeting with the staff.
   - **Approval Process**: After the verification meeting, staff will approve or disapprove the doctor's profile. Only verified doctors are listed in the system for patients to book appointments with.

### 3. **Staff Role**
   - **Verification of Doctors**: Staff members are responsible for verifying new doctor registrations. They schedule and manage verification meetings.
   - **Approve or Reject**: Once the meeting occurs, staff will review and approve or reject the doctor's profile.
   - **Notifications**: Staff members are notified when a new doctor registers and when meetings occur.

### 4. **Admin Role**
   - **Manage Staff**: Admins have the ability to create or delete staff members and admin members.

## How It Works

1. **Patient Registers and Logs In**  
   Once logged in, the patient describes their health issue.

2. **AI Diagnosis**  
   The description is sent to the ChatGPT API for disease prediction, symptom matching, and home remedy suggestions.

3. **Doctor Search**  
   Patients view doctor categories and search by specialties that match their predicted categories.

4. **Book an Appointment**  
   After selecting a doctor, the patient can book an appointment.

5. **Doctor Approves or Rejects**  
   The doctor receives an email notification and can approve or reject the appointment request.

6. **Doctor Verification Process**  
   When a new doctor registers, staff members schedule a verification meeting to ensure the doctor's legitimacy.

7. **Admin Controls**  
   Admins can manage the system by adding or removing staff members and overseeing the doctor verification process.

---

For more details, feel free to explore the documentation and start using the app!
