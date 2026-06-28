
<template>
    <div>
        <div v-if="notification.message" :class="['notification', notification.type]">
            {{ notification.message }}
        </div>

        <div class="layout">
            <router-view v-slot="{ Component }">
                <component :is="Component" :selected-employee="selectedEmployee" @employee-added="handleRefreshWithMsg" @employee-updated="handleRefreshWithMsg" @employee-error="showNotification" @employee-cancel="clearSelection" />
            </router-view>
        </div>
    </div>
</template>

<script>
    import bus from './eventBus';

    export default {
        components: {},
        data() {
            return {
                selectedEmployee: null,
                notification: {
                    message: '',
                    type: ''
                }
            };
        },
        methods: {
            handleEditEmployee(emp) {
                this.selectedEmployee = emp;
            },
            handleRefreshWithMsg(payload) {
                // payload: { message, type }
                this.selectedEmployee = null;
                if (payload && payload.message) this.showNotification(payload);
            },
            showNotification(payload) {
                if (!payload) return;
                this.notification.message = payload.message || '';
                this.notification.type = payload.type || 'info';
                // clear after 3s
                setTimeout(() => {
                    this.notification.message = '';
                    this.notification.type = '';
                }, 3000);
            },
            clearSelection() {
                this.selectedEmployee = null;
            }
        },
        mounted() {
            bus.on('notification', (payload) => {
                this.showNotification(payload);
            });
        }
    };
</script>

